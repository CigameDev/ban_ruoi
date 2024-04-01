// Participle Copyright (c) 2017-2020 James Allen and Cogent Whir
//

/* ---------------------------------------------------------------------
   Change History:

   - 01 Jun 2017 - Created.
   - 01 May 2018 - Updates for version 1.1.
   				 - Add particleID to DeathEventInfo. Useful if the client
   				   has made of the particleID for constructing their own
   				   data structures.
   				 - Add support for attaching game objects to particles.
   				   AddPositionAttachment, AddFollowerAttachment, etc.
   				 - Add support for event triggering by particle speed. 
   - 15 Dec 2020 - Updates for version 1.2:
                 - Fix issue where custom particle data got trashed. 
                   Moved SetParticles to occur after SetCustomParticleData.
                   See detailed note below, this date.
                 - Add option to select either Update or LateUpdate for
                   when dispatch will be performed.  LateUpdate gives more
                   accurate results when particles are interacting with
                   objects, e.g. object positions.
                 - Add methods to set and get client data by key, 
                   SetClientDataByKey(), GetClientDataByKey().
                 - Add Clean Up On Disable option. 
                 - Unity version is now 2018-4 LTS for asset store 
                   submission.

                
   --------------------------------------------------------------------- */


/* ---------------------------------------------------------------------*/
/*!
@file 		ParticleEventDispatcher.cs
@author 	James Allen - Cogent Whir
@version 	1.2
@brief 		Place this script on a particle system game object. It will dispatch particle events.	
	
------------------------------------------------------------------------ */

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using CogentWhir.Participle.Utilities;
using System.Linq;

namespace CogentWhir.Participle
{

    /* -----------------------------------------------------------------------------------------------------
		-- Participle --
		
		This script detects and dispatches events for a Shuriken particle system.

		Place this script on the same game object that contains a ParticleSystem.

	   ------------------------------------------------------------------------------------------------------ */

    /// <summary>
    /// This abstract class enables clients to define their own data to be associated
    /// with each particle in a particle system.  This data may then be accessed whenever
    /// an event is received for a particle.
    /// 
    /// To use this ParticleInfoClientData, create a sub-class that inherits from this class 
    /// and which defines the data and methods to be associated with each particle. 
    /// </summary>
    public abstract class ParticleInfoClientData { }

    /// <summary>
    /// The types of events that may be issued for a particle system.
    /// Birth and death events are handled separately.
    /// </summary>
    public enum EventTriggerType
    {

        /// <summary>
        /// An event issued based on the length of time a particle has been alive.
        /// </summary>
        TimeLived,

        /// <summary>
        /// An event issued based on the distance a particle has traveled.
        /// </summary>
        DistanceTraveled,

        /// <summary>
        /// An event issued based on the current size of a particle.
        /// </summary>
        Size,

        /// <summary>
        /// An event issued based on the remaining lifetime of a particle.
        /// </summary>
        RemainingLifetime,

        /// <summary>
        /// An event issued based on the distance of a particle to a specified 
        /// transform.
        /// </summary>
        DistanceTo,

        /// <summary>
        /// An event issued every frame. 
        /// </summary>
        Frame,

        /// <summary>
        /// A custom event trigger for which the client specifies a condition processing
        /// method.
        /// </summary>
        Custom,

        /// <summary>
        /// An event issued based on the current speed of a particle.
        /// </summary>
        Speed

    }

    /// <summary>
    /// The frequency with which events will be triggered.
    /// </summary>
    public enum EventTriggerMode
    {

        /// <summary>
        /// A single event is issued when the target value is first met.
        /// </summary>
        /// <remarks>
        /// Associated event trigger properties: 
        /// - _target_value_
        /// 
        /// Example:
        /// 
        /// If the event type is DistanceTraveled and _target_value_ is 10, an event will be
        /// issued once when the particle has traveled a distance of 10 units.
        /// </remarks>
        OneShot,

        /// <summary>
        /// An event is issued every time the target value is met.
        /// </summary>
        /// <remarks>
        /// Associated event trigger properties: 
        /// - _target_value_ - the value that triggers the event
        /// - _repeat_count_ - how many times the event can trigger
        /// 
        /// Example:
        /// 
        /// If the event type is Size, _target_value_ is 5, and _repeat_count_ is 3,
        /// an event will be issued the first 3 times the particle has a size of 5. 
        /// Note the implication here that, if the event is to be issued more than once,
        /// the particle size must be fluctuating smaller and larger.
        /// 
        /// Note that equality is determined within the tolerance range specified for the event trigger.
        /// Also, the event will trigger only once each time the target value is
        /// achieved. For our example, if the particle size goes to 5 and stays there,
        /// the event will trigger just once.
        /// </remarks>
        Repeat,

        /// <summary>
        /// Events will repeat according to an iterative specification.
        /// A typical usage would be to have an event issued for a particle every 2 seconds
        /// during its lifetime.
        /// </summary>
        /// <remarks> 
        /// Associated event trigger properties: 
        /// - _start_value_   - the initial value that triggers the event
        /// - _increment_     - determines the 2..n trigger values
        /// - _repeat_count_  - how many times the event will trigger
        /// 
        /// An event is issued when _start_value_ is first met.
        /// Thereafter an event is issued whenever the particle's target property 
        /// equals the previous event value plus _increment_. The number of events which will 
        /// be issued is determined by the _repeat_count_.
        /// 
        /// Example:
        /// 
        /// Event type = TimeLived, _start_value_ = 5, _increment_ = 2.5, _repeat_count_ = RepeatInfinite.
        /// An event will be issued at 5 secs, 7.5 secs, 10 secs, 12.5 secs, etc. for the lifetime of the particle. 
        /// </remarks>
        RepeatByIncrement,

        /// <summary>
        /// Events will according to an iterative specification.
        /// A typical usage would be to have an event issued for a particle every time
        /// its size has diminished by 2 from its previous value.
        /// </summary>
        /// <remarks>
        /// Associated event trigger properties: 
        /// - _start_value_   - the initial value that triggers the event
        /// - _decrement_     - determines the 2..n trigger values
        /// - _repeat_count_  - how many times the event will trigger
        /// 
        /// An event is issued when _start_value_ is first met.
        /// Thereafter, an event is issued whenever the particle's target property 
        /// equals the previous event value minus _decrement_.  The number of events which will 
        /// be issued is determined by the _repeat_count_.
        /// 
        /// Example:
        /// 
        /// Event type = Size, _start_value_ = 10, _decrement_ = 2, _repeat_count_ = 4.
        /// An event will be issued when the particle is size 10, size 8, size 6, and size 4.
        /// 
        /// Note that if _repeat_count_ had been RepeatInfinitely, the final event would have been issued at size 0,
        /// since particles cannot have a negative size.
        /// </remarks>
        RepeatByDecrement,

        /// <summary>
        /// A mode that is used when the associated type has no modal behavior.
        /// For example, Frame events are always invoked once per frame and have no
        /// trigger properties.
        /// </summary>
        /// <remarks>
        /// Associated event trigger properties: 
        /// - None
        /// 
        /// Example:
        /// 
        /// Frame and Custom event types are examples.
        /// </remarks>
        None

    }

    /// <summary>
    /// For Repeat<x> events defines how the number of repetitions is determined.
    /// </summary>
    public enum EventTriggerRepeatCount
    {

        /// <summary>
        /// The event will trigger whenever the condition is met over the life of the particle.
        /// </summary>
        RepeatInfinite,

        /// <summary>
        /// The event will trigger no more than a specified number of times
        /// over the life of the particle.
        /// </summary>
        RepeatForCount

    }

    /// <summary>
    /// This class provides the particle event dispatch features of the Participle package.
    /// 
    /// Place it on a game object in your scene that also contains a Unity ParticleSystem
    /// component. Events will be generated for that component. 
    /// </summary>
    public partial class ParticleEventDispatcher : MonoBehaviour
    {

        // For globally enabling/disabling event dispatch, e.g. if setup was not
        // successful.
        /// <summary>
        /// Whether or not the dispatcher is enabled. When disabled, all particle tracking and dispatch is off.
        /// </summary>
        [Tooltip("Whether or not the dispatcher is enabled. When disabled, all particle tracking and dispatch is off.")]
        public bool doDispatch = true;

        // Exclude the following enum from appearing in the user docs.
        /// @cond INTERNAL
        public enum DispatchTime
        {
            Update,
            LateUpdate
        }
        /// @endcond

        /// <summary>
		/// When event dispatch will be performed. LateUpdate is recommended to ensure better tracking with object positions.
		/// </summary>
        /// <remarks>
        ///  The default is set to be Update to ensure backwards compatibility of effects with this version
        ///  of Participle. Generally speaking, however, more accurate position information for any objects
        ///  that may be interacting with particles can be obtained by selecting LateUpdate. When creating new
        /// effects it is recommended to select LateUpdate.
        /// </remarks>
		[Tooltip("When to perform event dispatch. LateUpdate is recommended to ensure better tracking with object positions. Defaults to Update for backwards compatibility.")]
        public DispatchTime dispatchTime = DispatchTime.Update;

        /// <summary>
        /// Whether or not the dispatcher should clean up when its game object is disabled. If true, all event triggers
        /// added at runtime (i.e. non-persistent events) will be removed when the game object is set disabled.
        /// </summary>
        /// <remarks>
        /// Enabling the option will cause all non-persistent event listeners
        /// (i.e.those added by using the API) to be removed when the particle system is disabled. This is
        /// useful when you need to enable and disable a particle system object during a scene. If a particle
        /// system object is always enabled or you haven't added Participle event triggers using the runtime
        /// API, you don't need to set this.
        /// </remarks>
        [Tooltip("Whether or not the dispatcher should clean up when its game object is disabled.")]
        public bool cleanupOnDisable = false;

        // Exclude the following properties/classes/methods from appearing in the user docs.
        /// @cond INTERNAL

        // Particle event listeners.
        public ParticleBirthEvent birthEvent;
        public ParticleDeathEvent deathEvent;

        // Dispatcher events.
        public DispatcherFrameStartEvent dispatchStartEvent;
        public DispatcherFrameEndEvent dispatchEndEvent;

        // This class contains all the static descriptive information about an event trigger.
        [Serializable]
        public class EventTrigger
        {

            public string name;

            // A unique id for this trigger.
            // For triggers created in the editor, this value will be set at Awake time.
            // For triggers created through the API, it will be set at trigger creation time.
            public int uid;

            public EventTriggerType type;
            public EventTriggerMode mode;

            // This flag will be true when the trigger was defined via the inpector UI.
            // It will be false when the trigger was defined via the API.
            // We use this distinction so we can ensure that all non-persistent event listeners
            // are removed when the event dispatcher is destroyed.
            public bool isPersistent;

            // This flag will be true for a global trigger.
            // It will be false when the trigger applies only to a specific particle.
            // By making this distinction we are able to remove event listeners for particle
            // triggers when the trigger is removed.
            public bool isGlobal;

            // Event trigger target values... 
            // Only one is used for a given trigger, based on its type.
            // --------------------------------------------------------

            // Used when the event type is TimeLived.
            public float timeLived;

            // Used when the event type is DistanceTraveled.
            public float distanceTraveled;

            // Used when the event type is Size.
            public float size;

            // Used when the event type is RemainingLifetime.
            public float remainingLifetime;

            // Used when the event type is DistanceTo.
            public float distanceTo;
            public Transform distanceToTarget;

            // Used when the event type is Custom.
            public CustomTriggerEvent customEvaluator;

            // Used when the event type is Speed.
            public float speed;


            // --------------------------------------------------------

            // Used for all event types whose target property is a float.
            // When comparing a particle property for equality to a target value this
            // is the amount of "slop" we will allow and still call it equal.
            // The way in which tolerance is used depends on the event type and mode:
            // - TimeLived, DistanceTraveled - all modes: 
            //   tolerance is + range beyond target value since these values can never decrease.
            // - Otherwise:
            //   tolerance is a +/- range around target value.
            public float toleranceFloat;

            // Used by all Repeat<x> events....

            // Used by the editor UI to determine whether or not to show the trigger limit
            // count field.
            public EventTriggerRepeatCount repeatCountType;

            // The number of times this event may be triggered.
            // A value of zero means the event may repeat indefinitely (i.e. RepeatInfinite).
            public uint triggerLimit;

            // Used by RepeatByIncrement events...
            // The amount to add to the previously achieved property value to determine
            // the property value at which the next event will trigger.
            public float increment;

            // Used by RepeatByDecrement events...
            // The amount to subtract from the previously achieved property value to determine
            // the property value at which the next event will trigger.
            public float decrement;

            public ParticleConditionalEvent eventHandlers;

            // Constructor for use by the event trigger API.
            // Constructs most event trigger types. Assigns a new trigger uid.
            public EventTrigger(EventTriggerType type,
                EventTriggerMode mode,
                float targetValue,
                float delta,
                uint triggerLimit,
                float tolerance,
                Transform targetTransform,
                UnityAction<ParticleConditionalInfo> call,
                string name,
                int uid)
            {

                CreateEventTrigger(type, mode, targetValue, delta, triggerLimit,
                    tolerance, targetTransform, call, name, uid);

            }

            // Constructor for use by the event trigger API.
            // Construct a new Custom Event trigger with a new trigger uid.
            public EventTrigger(EventTriggerType type,
                EventTriggerMode mode,
                UnityAction<CustomTriggerInfo> evaluator,
                UnityAction<ParticleConditionalInfo> call,
                string name,
                int uid)
            {

                CreateEventTrigger(type, mode, 0, 0, 0, 0, null, call, name, uid);

                customEvaluator = new CustomTriggerEvent();
                customEvaluator.AddListener(evaluator);

            }

            // Copy constructor for use by the event trigger API.
            /*
			public EventTrigger(EventTrigger source) {

				// Copy all the field values of the source descriptor.
				this.type = source.type;
				this.mode = source.mode;
				this.timeLived = source.timeLived;
				this.distanceTraveled = source.distanceTraveled;
				this.size = source.size;
				this.remainingLifetime = source.remainingLifetime;
				this.distanceTo = source.distanceTo;
				this.distanceToTarget = source.distanceToTarget;
				this.increment = source.increment;
				this.decrement = source.decrement;
				this.triggerLimit = source.triggerLimit;
				this.repeatCountType = source.repeatCountType;
				this.toleranceFloat = source.toleranceFloat;

				this.name = new string(name);

				// We're making a deep copy.
				eventHandlers = new ParticleConditionalEvent();
				//source.eventHandlers.
				//this.eventHandlers.AddListener(call);

				this.uid = source.uid;

			}
			*/

            // Populate a new event trigger.
            private void CreateEventTrigger(EventTriggerType type,
                EventTriggerMode mode,
                float targetValue,
                float delta,
                uint triggerLimit,
                float tolerance,
                Transform targetTransform,
                UnityAction<ParticleConditionalInfo> call,
                string name,
                int uid)
            {

                // Fill-in the relevant values of the trigger descriptor.
                this.type = type;
                this.mode = mode;
                switch (this.type)
                {
                    case EventTriggerType.TimeLived:
                        this.timeLived = targetValue;
                        break;
                    case EventTriggerType.DistanceTraveled:
                        this.distanceTraveled = targetValue;
                        break;
                    case EventTriggerType.Size:
                        this.size = targetValue;
                        break;
                    case EventTriggerType.RemainingLifetime:
                        this.remainingLifetime = targetValue;
                        break;
                    case EventTriggerType.DistanceTo:
                        this.distanceTo = targetValue;
                        this.distanceToTarget = targetTransform;
                        break;
                    case EventTriggerType.Frame:
                        break;
                    case EventTriggerType.Speed:
                        this.speed = targetValue;
                        break;
                }
                switch (this.mode)
                {
                    case EventTriggerMode.OneShot:
                        this.increment = 0;
                        this.decrement = 0;
                        break;
                    case EventTriggerMode.Repeat:
                        this.increment = 0;
                        this.decrement = 0;
                        break;
                    case EventTriggerMode.RepeatByIncrement:
                        this.increment = delta;
                        this.decrement = 0;
                        break;
                    case EventTriggerMode.RepeatByDecrement:
                        this.increment = 0;
                        this.decrement = delta;
                        break;
                }
                this.triggerLimit = triggerLimit;
                if (triggerLimit == 0)
                {
                    this.repeatCountType = EventTriggerRepeatCount.RepeatInfinite;
                }
                else
                {
                    this.repeatCountType = EventTriggerRepeatCount.RepeatForCount;
                }
                this.toleranceFloat = tolerance;
                this.name = name;
                this.uid = uid;

                this.eventHandlers = new ParticleConditionalEvent();
                this.eventHandlers.AddListener(call);

                this.customEvaluator = null;

                // This trigger came from the API so it's a non-persistent trigger.
                this.isPersistent = false;

            }
        }

        [HideInInspector]
        public List<EventTrigger> globalTriggers = new List<EventTrigger>();

        /// @endcond

        // ---------------------------------------------------------------------------
        // -- Particle Events --
        // ---------------------------------------------------------------------------
        /// <summary>
        /// INTERNAL. Abstract base class for particle event information classes. Not a part
        /// of the user API. 
        /// </summary>
        public abstract class ParticleEventInfo
        {

            // Reference to the particle event dispatcher issuing this event.
            protected ParticleEventDispatcher m_dispatcher;

            // The particle system and particles array index for this particle.
            protected ParticleSystem m_particleSystem;
            protected ParticleSystem.Particle[] m_particles;
            protected int m_index;

            // A copy of the particle data at the time the event was issued.
            protected ParticleSystem.Particle m_particle;

            // The particleInfo key for this particle.
            protected uint m_particleID;

            // The uid for the trigger associated with this event.
            protected int m_uid;

            // Reference to the user-specified client data for this particle, if any.
            protected ParticleInfoClientData m_clientData;

            // Upgrade internal member variables.
            protected void BaseInit(ParticleEventDispatcher dispatcher,
                ParticleSystem particleSystem,
                ParticleSystem.Particle[] particles,
                ParticleSystem.Particle particle,
                int index,
                uint particleID,
                int uid,
                ParticleInfoClientData clientData)
            {

                m_dispatcher = dispatcher;
                m_particleSystem = particleSystem;
                m_particles = particles;
                m_particle = particle;
                m_index = index;
                m_particleID = particleID;
                m_uid = uid;
                m_clientData = clientData;
            }

            /// <summary>
            /// Reference to the particle event dispatcher that issued this event.
            /// </summary>
            public ParticleEventDispatcher dispatcher
            {
                get { return m_dispatcher; }
            }

            /// <summary>
            /// Reference to the particle system that experienced the event.
            /// </summary>
            public ParticleSystem particleSystem
            {
                get { return m_particleSystem; }
            }

            /// <summary>
            /// Reference to the current particles array that contains the particle
            /// that is the subject of this event. If your event handler is going to
            /// update some property of the particle, use this array instead of making your
            /// own calls to GetParticles and SetParticles. It will be much more efficient.
            /// The event dispatcher will call SetParticles when it has finished processing
            /// all event triggers for the current frame. 
            /// </summary>
            public ParticleSystem.Particle[] particles
            {
                get { return m_particles; }
            }

            /// <summary>
            /// The index in the ParticleSystem particles array for this particle.
            /// </summary>
            public int index
            {
                get { return m_index; }
            }

            /// <summary>
            /// The Participle id for this particle.
            /// </summary>
            public uint particleID
            {
                get { return m_particleID; }
            }

            /// <summary>
            /// The unique id for the trigger that caused this event to be dispatched.
            /// Primarily useful with conditional event triggers, not birth and death events.
            /// </summary>
            public int uid
            {
                get { return m_uid; }
            }

            /// <summary>
            /// The particle information at the time of the event. This is a copy of the particle
            /// data. To alter the data, use the ParticleSystem GetParticles/SetParticles methods.
            /// </summary>
            public ParticleSystem.Particle particle
            {
                get { return m_particle; }
            }

            /// <summary>
            /// Reference to the particle's client data at the time of the event.
            /// The value will be null if no client data exists for this particle.
            /// </summary>
            public ParticleInfoClientData clientData
            {
                get { return m_clientData; }
            }
        }

        /* ------------------------------------------------------------------
		   -- Death Event Info --
		   ------------------------------------------------------------------ */
        /// <summary>
        /// The information passed with every particle death event.
        /// </summary>
        /// <remarks>
        /// The event handler for a death event must accept a single parameter of this type.
        /// Use the passed object reference to access information about the particle for
        /// which the event was issued. 
        /// </remarks>
        public class ParticleDeathInfo
        {

            // Reference to the particle event dispatcher issuing this event.
            private ParticleEventDispatcher m_dispatcher;

            // The particle system for this particle.
            private ParticleSystem m_particleSystem;

            // The particleInfo key for this particle.
            protected uint m_particleID;

            // A copy of the particle data at the time the event was issued.
            private ParticleSystem.Particle m_particle;

            // Reference to the user-specified client data for this particle, if any.
            private ParticleInfoClientData m_clientData;

            // The uid all death events.
            protected int m_uid;

            /// @cond INTERNAL
            /// <summary>
            /// INTERNAL.  Intended only for use by the particle event dispatcher.
            /// Initializes the content of a particle event. 
            /// </summary>
            public void Init(ParticleEventDispatcher dispatcher,
                ParticleSystem particleSystem,
                uint particleID,
                ParticleSystem.Particle particle,
                ParticleInfoClientData clientData)
            {

                m_dispatcher = dispatcher;
                m_particleSystem = particleSystem;
                m_particleID = particleID;
                m_particle = particle;
                m_clientData = clientData;
                m_uid = death_event_uid;
            }
            /// @endcond

            /// <summary>
            /// Reference to the particle event dispatcher that issued this event.
            /// </summary>
            public ParticleEventDispatcher dispatcher
            {
                get { return m_dispatcher; }
            }

            /// <summary>
            /// Reference to the particle system that experienced the event.
            /// </summary>
            public ParticleSystem particleSystem
            {
                get { return m_particleSystem; }
            }

            /// <summary>
            /// The Participle id for this particle. Because the particle has died, this id is only
            /// valid for the duration of this event call. Future calls to Participle methods using this
            /// id will have a null/error result.
            /// </summary>
            public uint particleID
            {
                get { return m_particleID; }
            }

            /// <summary>
            /// The particle information at the time of death. This particle is no longer
            /// part of the particle system.  This was its final state.
            /// </summary>
            public ParticleSystem.Particle particle
            {
                get { return m_particle; }
            }

            /// <summary>
            /// The unique id for all death events.
            /// </summary>
            public int uid
            {
                get { return m_uid; }
            }

            /// <summary>
            /// Reference to the particle's client data at the time of death.
            /// The value will be null if no client data existed for this particle.
            /// This client data is no longer being tracked by the dispatcher 
            /// because this particle is dead.
            /// </summary>
            public ParticleInfoClientData clientData
            {
                get { return m_clientData; }
            }
        }

        /// @cond INTERNAL
        [Serializable]
        public class ParticleDeathEvent : UnityEvent<ParticleDeathInfo> { }
        /// @endcond

        /* ------------------------------------------------------------------
		   -- Birth Event Info --
		   ------------------------------------------------------------------ */
        /// <summary>
        /// The information passed with every particle birth event.
        /// </summary>
        /// <remarks>
        /// The event handler for a birth event must accept a single parameter of this type.
        /// Use the passed object reference to access information about the particle for
        /// which the event was issued. 
        /// </remarks>
        public class ParticleBirthInfo : ParticleEventInfo
        {

            /// @cond INTERNAL
            /// <summary>
            /// INTERNAL.  Intended only for use by the particle event dispatcher.
            /// Initializes the content of a particle event. 
            /// </summary>
            public void Init(ParticleEventDispatcher dispatcher,
                ParticleSystem particleSystem,
                ParticleSystem.Particle[] particles,
                ParticleSystem.Particle particle,
                int index,
                uint particleID,
                ParticleInfoClientData clientData)
            {

                BaseInit(dispatcher, particleSystem, particles, particle, index, particleID,
                    birth_event_uid, clientData);
            }
            /// @endcond

        }

        /// @cond INTERNAL
        [Serializable]
        public class ParticleBirthEvent : UnityEvent<ParticleBirthInfo> { }
        /// @endcond

        /* ------------------------------------------------------------------
		   -- Conditional Event Info --
		   ------------------------------------------------------------------ */
        /// <summary>
        /// The information passed with every particle conditional event.
        /// </summary>
        /// <remarks>
        /// The event handler for a conditional event must accept a single parameter of this type.
        /// Use the passed object reference to access information about the particle for
        /// which the event was issued. 
        /// </remarks>
        public class ParticleConditionalInfo : ParticleEventInfo
        {

            /// @cond INTERNAL
            /// <summary>
            /// INTERNAL. Intended only for use by the particle event dispatcher.
            /// Initializes the content of a particle event. 
            /// </summary>
            public void Init(ParticleEventDispatcher dispatcher,
                ParticleSystem particleSystem,
                ParticleSystem.Particle[] particles,
                ParticleSystem.Particle particle,
                int index,
                uint particleID,
                int uid,
                ParticleInfoClientData clientData)
            {

                BaseInit(dispatcher, particleSystem, particles, particle, index, particleID, uid, clientData);
            }
            /// @endcond
        }

        /// @cond INTERNAL
        [Serializable]
        public class ParticleConditionalEvent : UnityEvent<ParticleConditionalInfo> { }
        /// @endcond

        // ---------------------------------------------------------------------------
        // -- Dispatcher Events --
        // ---------------------------------------------------------------------------
        /// <summary>
        /// INTERNAL. Abstract base class for dispatcher event information classes. Not a part
        /// of the user API. 
        /// </summary>
        public abstract class DispatcherEventInfo
        {

            // Reference to the particle event dispatcher issuing this event.
            protected ParticleEventDispatcher m_dispatcher;

            // The particle system associated with the dispatcher.
            protected ParticleSystem m_particleSystem;

            // The uid for the trigger associated with this event.
            protected int m_uid;

            // Upgrade internal member variables.
            protected void BaseInit(ParticleEventDispatcher dispatcher,
                ParticleSystem particleSystem,
                int uid)
            {

                m_dispatcher = dispatcher;
                m_particleSystem = particleSystem;
                m_uid = uid;
            }

            /// <summary>
            /// Reference to the particle event dispatcher that issued this event.
            /// </summary>
            public ParticleEventDispatcher dispatcher
            {
                get { return m_dispatcher; }
            }

            /// <summary>
            /// Reference to the particle system associated with the dispatcher.
            /// </summary>
            public ParticleSystem particleSystem
            {
                get { return m_particleSystem; }
            }

            /// <summary>
            /// The unique id for the trigger that caused this event to be dispatched.
            /// Primarily useful with conditional event triggers, not birth and death events.
            /// </summary>
            public int uid
            {
                get { return m_uid; }
            }
        }

        /* ------------------------------------------------------------------
		   -- Frame Start Event Info --
		   ------------------------------------------------------------------ */
        /// <summary>
        /// The information passed with every dispatcher frame start event.
        /// </summary>
        /// <remarks>
        /// The event handler for a dispatcher frame start event must accept a single parameter of this type.
        /// Use the passed object reference to access information about the dispatcher for
        /// which the event was issued. 
        /// </remarks>
        public class DispatcherFrameStartInfo : DispatcherEventInfo
        {

            /// @cond INTERNAL
            /// <summary>
            /// INTERNAL.  Intended only for use by the particle event dispatcher.
            /// Initializes the content of a dispatcher event. 
            /// </summary>
            public void Init(ParticleEventDispatcher dispatcher,
                ParticleSystem particleSystem)
            {

                BaseInit(dispatcher, particleSystem, frame_start_event_uid);
            }
            ///@endcond
        }

        /// @cond INTERNAL
        [Serializable]
        public class DispatcherFrameStartEvent : UnityEvent<DispatcherFrameStartInfo> { }
        /// @endcond

        /* ------------------------------------------------------------------
		   -- Frame End Event Info --
		   ------------------------------------------------------------------ */
        /// <summary>
        /// The information passed with every dispatcher frame end event.
        /// </summary>
        /// <remarks>
        /// The event handler for a dispatcher frame end event must accept a single parameter of this type.
        /// Use the passed object reference to access information about the dispatcher for
        /// which the event was issued. 
        /// </remarks>
        public class DispatcherFrameEndInfo : DispatcherEventInfo
        {

            /// @cond INTERNAL
            /// <summary>
            /// INTERNAL.  Intended only for use by the particle event dispatcher.
            /// Initializes the content of a dispatcher event. 
            /// </summary>
            public void Init(ParticleEventDispatcher dispatcher,
                ParticleSystem particleSystem)
            {

                BaseInit(dispatcher, particleSystem, frame_end_event_uid);
            }
            /// @endcond
        }

        /// @cond INTERNAL
        [Serializable]
        public class DispatcherFrameEndEvent : UnityEvent<DispatcherFrameEndInfo> { }
        /// @endcond

        /* ------------------------------------------------------------------
		   -- Custom Trigger Handler Info --
		   ------------------------------------------------------------------ */
        /// <summary>
        /// The information passed with every particle custom trigger event.
        /// </summary>
        /// <remarks>
        /// The evaluator for a custom trigger event must accept a single parameter of this type.
        /// Use the passed object reference to access information about the particle for
        /// which the event was issued.
        /// 
        /// The evaluator handling this event conveys to the dispatcher whether or not the 
        /// the associated event should be issued by setting the *doTrigger* property to true. 
        /// </remarks>
        public class CustomTriggerInfo : ParticleEventInfo
        {

            // Whether or not the trigger will be activated. This will be set
            // by the custom evaluator method.
            private bool m_doTrigger;

            /// <summary>
            /// INTERNAL. Intended only for use by the particle event dispatcher.
            /// Initializes the content of a particle event. 
            /// </summary>
            public void Init(ParticleEventDispatcher dispatcher,
                ParticleSystem particleSystem,
                ParticleSystem.Particle[] particles,
                ParticleSystem.Particle particle,
                int index,
                uint particleID,
                int uid,
                ParticleInfoClientData clientData,
                bool doTrigger)
            {

                BaseInit(dispatcher, particleSystem, particles, particle, index, particleID, uid, clientData);

                m_doTrigger = false;
            }

            /// <summary>
            /// Whether or not the trigger will be activated.
            /// This must be set by the custom evaluator method.
            /// 
            /// *true*  => the trigger will be activated
            /// *false* => the trigger will not be activated
            /// </summary>
            public bool doTrigger
            {
                get { return m_doTrigger; }
                set { m_doTrigger = value; }
            }
        }

        /// @cond INTERNAL
        [Serializable]
        public class CustomTriggerEvent : UnityEvent<CustomTriggerInfo> { }
        /// @endcond

        // ---------------------------------------------------------------------------
        // -- Dispatcher Public Methods --
        // ---------------------------------------------------------------------------

        /// <summary>
        /// Get the particle system associated with this event dispatcher. Valid after the Awake
        /// phase of initialization is complete.
        /// </summary>
        public ParticleSystem GetParticleSystem()
        {

            return partSystem;
        }

        /// <summary>
        /// Set the client data for a specified particle. If the specified particle does
        /// not exist (e.g. is dead), no action will be taken. 
        /// </summary>
        /// <param name='particleID'>
        /// The particle identifier. Is included in the data associated with a particle event.  
        /// </param>
        /// <param name='clientData'>
        /// The data to be associated with the specified particle. 
        /// The client defines a class that inherits from ParticleInfoClientData and contains
        /// the client data. 
        /// </param>
        public void SetClientData(uint particleID, ParticleInfoClientData clientData)
        {

            if (particleInfo.ContainsKey(particleID))
            {
                particleInfo[particleID].clientData = clientData;
            }
        }


        /// <summary>
        /// Get the client data for a specified particle. If the specified particle does
        /// not exist, returns null.
        /// </summary>
        /// <param name='particleID'>
        /// The particle identifier. It is included in the data associated with a particle event.  
        /// </param>
        /// To-Do:  Document storage mgmt. aspects of this interface, e.g. this is a ref to the
        /// client data, not a copy of the data.  When particle dies, ref will become null.
        public ParticleInfoClientData GetClientData(uint particleID)
        {

            if (particleInfo.ContainsKey(particleID))
            {
                return particleInfo[particleID].clientData;
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// Set a value for the client data to be populated for each particle on birth.
        /// If this data is to apply to every particle birthed by the particle system,
        /// this method must be invoked prior to any particle emissions from the system.
        /// </summary>
        /// <remarks>
        /// Use of this method is optional. If it is not invoked, clientData for a particle
        /// will be null until SetClientData is called for the particle.
        /// </remarks>
        /// <param name='defaultClientData'>
        /// A reference to client data. The reference will be stored in the data
        /// maintained for each particle and will be included with the event information
        /// whenever an event is dispatched.
        /// </param>
        public void SetDefaultClientData(ParticleInfoClientData defaultClientData)
        {

            this.defaultClientData = defaultClientData;
        }

        /// <summary>
        /// Set keyed client data for a specified particle. If the specified particle does
        /// not exist (e.g. is dead), no action will be taken. 
        /// </summary>
        /// <remarks>
        /// Use this method when you need to store client data using a unique key.
        /// Storing client data by key allows multiple scripts to store, read and modify
        /// only the data that is of interest to that script, without the need to be aware
        /// that other scripts may also be modifying client data for the same particle.
        /// This can be especially important in the case when scripts are modifying client
        /// data and the order of invocation of the modifying event handlers is unknown.
        /// It is recommended to only use this feature if it is needed, since there is some
        /// additional overhead in storing and fetching data by key. In general it is 
        /// preferred to use SetClientData() and GetClientData().
        /// </remarks>
        /// <param name='particleID'>
        /// The particle identifier. Is included in the data associated with a particle event.  
        /// </param>
        /// <param name='key'>
        /// A string that identifies a set of client data for a specific purpose. The key is selected
        /// by the client and will be used to retrieve the data using GetClientDataByKey.
        /// </param>
        /// <param name='clientData'>
        /// The data to be associated with the specified particle. 
        /// The client defines a class that inherits from ParticleInfoClientData and contains
        /// the client data. 
        /// </param>
        public void SetClientDataByKey(uint particleID, string key, ParticleInfoClientData clientData)
        {

            if (particleInfo.ContainsKey(particleID))
            {
                if (particleInfo[particleID].clientDataDict.ContainsKey(key))
                {
                    particleInfo[particleID].clientDataDict[key] = clientData;
                }
                else
                {
                    particleInfo[particleID].clientDataDict.Add(key, clientData);
                }
            }
        }


        /// <summary>
		/// Get keyed client data for a specified particle. If the specified particle does
		/// not exist or the specified key does not exist, returns null.
        /// </summary>
        /// <remarks>
        /// Use this method when you need to retrieve client data that was stored by key.
        /// Storing client data by key allows multiple scripts to store, read and modify
        /// only the data that is of interest to that script, without the need to be aware
        /// that other scripts may also be modifying client data for the same particle.
        /// This can be especially important in the case when scripts are modifying client
        /// data and the order of invocation of the modifying event handlers is unknown.
        /// It is recommended to only use this feature if it is needed, since there is some
        /// additional overhead in storing and fetching data by key. In general it is 
        /// preferred to use SetClientData() and GetClientData().
        /// </remarks>
		/// <param name='particleID'>
		/// The particle identifier. It is included in the data associated with a particle event.  
		/// </param>
        /// <param name='key'>
		/// A string that identifies a set of client data for a specific purpose.  
		/// </param>
		/// To-Do:  Document storage mgmt. aspects of this interface, e.g. this is a ref to the
		/// client data, not a copy of the data.  When particle dies, ref will become null.
		public ParticleInfoClientData GetClientDataByKey(uint particleID, string key)
        {

            if (particleInfo.ContainsKey(particleID) && particleInfo[particleID].clientDataDict.ContainsKey(key))
            {
                return particleInfo[particleID].clientDataDict[key];
            }
            else
            {
                return null;
            }
        }


        public bool isCustomScale = false;
        public Transform referenceScaneTransform;
        public float ratioScale = 1f;

        /// <summary>
        /// Attach a GameObject to the specified particle. The position of the attached
        /// game object will be updated each frame to track the position of the particle.
        /// </summary>
        /// <remarks>
        /// Use this method when you want to attach a game object to a particle and have it match
        /// the particle's position exactly or move at a fixed offset from the particle.  Setting 
        /// the offset to Vector3.zero will cause the attachment to exactly match the particle's position. 
        /// If the specified particle does not exist (e.g. is dead), no action will be taken.
        /// </remarks> 
        /// <param name='particleID'>
        /// The particle identifier. Is included in the data associated with a particle event.  
        /// </param>
        /// <param name='go'>
        /// The game object to be attached to the specified particle.  
        /// </param>
        /// <param name='offset'>
        /// An offset from the particle at which the attached game object will be positioned. 
        /// </param>
        /// <param name='alignToTravelDirection'>
        /// If true, the forward axis of the attached object will be constrained to align with the 
        /// velocity vector of the particle. 
        /// </param>
        public void AddPositionAttachment(uint particleID, GameObject go, Vector3 offset, bool alignToTravelDirection)
        {

            if (particleInfo.ContainsKey(particleID))
            {
                if (particleInfo[particleID].attachments == null)
                {
                    // List doesn't exist yet.  Create it.
                    particleInfo[particleID].attachments = new List<GOAttachment>();
                }

                // Create the attachment and add it to the attachments list.
                GOAttachment attachment;
                attachment.type = AttachmentType.Position;
                attachment.go = go;
                attachment.offset = offset;
                attachment.followDistance = 0;
                attachment.alignToTravel = alignToTravelDirection;
                attachment.smoothedVelocity = Vector3.zero;
                attachment.smoothing = 0.0f;
                particleInfo[particleID].attachments.Add(attachment);

                // Position the attachment.
                attachment.go.transform.position =
                    ParticleHelper.ParticlePositionToWorldSpace(partSystem, particleInfo[particleID].particle.position)
                        + attachment.offset;
                UpdateSize(attachment,particleID);
                // if (isCustomScale)
                // {
                //     var scaleRef = referenceScaneTransform.transform.lossyScale;
                //     attachment.go.transform.localScale = scaleRef * ratioScale ;
                // }
                // else
                // {
                //     attachment.go.transform.localScale = Vector3.one * particleInfo[particleID].particle.GetCurrentSize(partSystem);
                // }

                if (attachment.alignToTravel)
                {

                    Vector3 totalVelocity = GetParticleTotalVelocity(particleID);
                    attachment.go.transform.localRotation = Quaternion.LookRotation(totalVelocity.normalized,
                                                                                    attachment.go.transform.up);
                }

            }
        }

        private void UpdateSize(GOAttachment attachment,uint _particleID)
        {
            if (isCustomScale)
            {
                var scaleRef = referenceScaneTransform.transform.lossyScale;
                attachment.go.transform.localScale = scaleRef * (ratioScale * particleInfo[_particleID].particle.GetCurrentSize(partSystem));
            }
            else
            {
                attachment.go.transform.localScale = Vector3.one * particleInfo[_particleID].particle.GetCurrentSize(partSystem);
            }
        }

        /// <summary>
        /// Attach a GameObject to the specified particle. The attached game object will be updated each
        /// frame to follow the particle at the specified distance.
        /// </summary>
        /// <remarks>
        /// Use this method when you want to attach a game object to a particle and have it follow
        /// the particle. In this case, the velocity vector of the particle is used to calculate 
        /// the attachment position each frame by projecting along the velocity vector by the specified
        /// follow distance. A follow distance of zero will cause the attachment to exactly match the 
        /// particle's position.
        /// If the specified particle does not exist (e.g. is dead), no action will be taken.
        /// </remarks> 
        /// <param name='particleID'>
        /// The particle identifier. Is included in the data associated with a particle event.  
        /// </param>
        /// <param name='go'>
        /// The game object to be attached to the specified particle.  
        /// </param>
        /// <param name='followDistance'>
        /// The distance at which the attachment will follow the particle.
        /// </param>
        /// <param name='smoothing'>
        /// Smoothness of follow motion. Larger values are smoother. Zero turns off smoothing.
        /// </param>
        /// <param name='alignToTravelDirection'>
        /// If true, the forward axis of the attached object will be constrained to align with the 
        /// velocity vector of the particle. 
        /// </param>
        public void AddFollowerAttachment(uint particleID, GameObject go, float followDistance, float smoothing,
                                          bool alignToTravelDirection)
        {
            if (particleInfo.ContainsKey(particleID))
            {
                if (particleInfo[particleID].attachments == null)
                {
                    // List doesn't exist yet.  Create it.
                    particleInfo[particleID].attachments = new List<GOAttachment>();
                }

                // Create the attachment and add it to the attachments list.
                GOAttachment attachment;
                attachment.type = AttachmentType.Follower;
                attachment.go = go;
                attachment.offset = Vector3.zero;
                attachment.followDistance = followDistance;
                attachment.alignToTravel = alignToTravelDirection;
                attachment.smoothedVelocity = GetParticleTotalVelocity(particleID);

                // Adjust smoothing so that larger values are smoother and 0 turns off smoothing.
                smoothing = Mathf.Abs(smoothing);
                if (smoothing > 0)
                {
                    attachment.smoothing = 1.0f / smoothing;
                }
                else
                {
                    attachment.smoothing = float.MaxValue;
                }

                particleInfo[particleID].attachments.Add(attachment);

                attachment.go.transform.position = GetFollowerPosition(
                    ParticleHelper.ParticlePositionToWorldSpace(partSystem, particleInfo[particleID].particle.position),
                    attachment.smoothedVelocity, followDistance);

                if (attachment.alignToTravel)
                {
                    attachment.go.transform.localRotation = Quaternion.LookRotation(attachment.smoothedVelocity.normalized,
                                                                                    attachment.go.transform.up);
                }
            }
        }

        /// <summary>
        /// Get all attached GameObjects from the specified particle. If the specified particle does
        /// does not exist (e.g. is dead), null will be returned.
        /// <param name='particleID'>
        /// The particle identifier. Is included in the data associated with a particle event.  
        /// </param>
        /// </summary>
        public GameObject[] GetAttachments(uint particleID)
        {
            GameObject[] gameObjects = null;
            if (particleInfo.ContainsKey(particleID))
            {
                if (particleInfo[particleID].attachments != null)
                {
                    int count = particleInfo[particleID].attachments.Count;
                    gameObjects = new GameObject[count];
                    int i = 0;
                    foreach (GOAttachment attachment in particleInfo[particleID].attachments)
                    {
                        gameObjects[i] = attachment.go;
                        i++;
                    }
                }
            }
            return gameObjects;
        }

        public List<GameObject> GetAllAttachments()
        {
            List<GameObject> gameObjects = new List<GameObject>();
            foreach (var keyPair in particleInfo)
            {
                if (keyPair.Value == null || keyPair.Value.attachments == null)
                {
                    continue;
                }
                foreach (var attachment in keyPair.Value.attachments)
                {
                    if (attachment.go != null)
                    {
                        gameObjects.Add(attachment.go);
                    }
                }
            }
            // if (particleInfo.ContainsKey(particleID)) {
            // 	if (particleInfo[particleID].attachments != null) {
            // 		foreach (GOAttachment attachment in particleInfo[particleID].attachments) {
            // 			gameObjects.Add( attachment.go);
            // 		}
            // 	}
            // }
            return gameObjects;
        }

        /// <summary>
        /// Remove an attached GameObject from the specified particle. If the specified particle does
        /// does not exist (e.g. is dead), no action will be taken.  
        /// <param name='particleID'>
        /// The particle identifier. Is included in the data associated with a particle event.  
        /// </param>
        /// <param name='go'>
        /// The attached game object to be removed from the specified particle.  
        /// </param>
        /// </summary>
        public void RemoveAttachment(uint particleID, GameObject go)
        {
            if (particleInfo.ContainsKey(particleID))
            {
                if (particleInfo[particleID].attachments != null)
                {
                    // Traverse list to find the specified attachment.
                    int removeIndex = -1;
                    if (particleInfo[particleID].attachments.Count > 0)
                        for (removeIndex = 0; removeIndex < particleInfo[particleID].attachments.Count; removeIndex++)
                        {
                            if (particleInfo[particleID].attachments[removeIndex].go == go)
                            {
                                break;
                            }
                        }
                    if (removeIndex >= 0)
                    {
                        particleInfo[particleID].attachments.RemoveAt(removeIndex);
                    }
                }
            }
        }

        /// <summary>
        /// Remove all attached GameObjects from the specified particle. If the specified particle does
        /// does not exist (e.g. is dead), no action will be taken.  
        /// <param name='particleID'>
        /// The particle identifier. Is included in the data associated with a particle event.  
        /// </param>
        /// </summary>
        public void RemoveAllAttachments(uint particleID)
        {
            if (particleInfo.ContainsKey(particleID))
            {
                if (particleInfo[particleID].attachments != null)
                {
                    int count = particleInfo[particleID].attachments.Count;
                    particleInfo[particleID].attachments.RemoveRange(0, count);
                }
            }
        }

        /// <summary>
        /// Remove all attached GameObjects from all particles.
        /// </summary>
        public void RemoveAllAttachments()
        {
            foreach (uint particleID in particleInfo.Keys)
            {
                RemoveAllAttachments(particleID);
            }
        }


        /// <summary>
        /// Set whether or not the dispatcher will update the particle system's
        /// particle array at the end of dispatch for each frame.
        /// </summary>
        /// <remarks>
        /// By default the dispatcher updates the particle array once per frame at
        /// the end of dispatch. This is done by calling the particle system SetParticles
        /// method. This enables event handlers to make changes to particles without
        /// needing to call GetParticles and SetParticles for every invocation of the handler.
        /// If for some reason you need to override the default behavior you can use this method.
        /// </remarks>
        /// <param name='doUpdate'>
        /// Whether or not particle array update will be performed.
        /// </param>
        public void SetParticleArrayUpdate(bool doUpdate)
        {

            this.doParticleArrayUpdate = doUpdate;
        }

        /// <summary>
        /// Get the number of particles associated with the particle event dispatcher
        /// that are currently living.
        /// </summary>
        public int GetNumParticlesAlive()
        {

            return numParticlesLiving;
        }

        /// <summary>
        /// Get the number of particles associated with the particle event dispatcher
        /// that are deceased. These particles are no longer being tracked by the dispatcher.
        /// </summary>
        public int GetNumParticlesDeceased()
        {

            return numParticlesDeceased;
        }

        /// <summary>
        /// Get the number of particles associated with the particle event dispatcher
        /// that have dispatch enabled. Particles are dispatch enabled by default, but may 
        /// have it disabled by calling SetEventDispatch.
        /// </summary>
        public int GetNumParticlesDispatchEnabled()
        {

            return (numParticlesLiving - numParticlesDispatchDisabled);
        }

        /// <summary>
        /// Get the number of particles associated with the particle event dispatcher
        /// that have dispatch disabled. Particles are dispatch enabled by default, but may
        /// have it disabled by calling SetEventDispatch.
        /// </summary>
        public int GetNumParticlesDispatchDisabled()
        {

            return numParticlesDispatchDisabled;
        }

        /// <summary>
        /// Get the length of time in seconds since the specified particle's birth.
        /// Returns zero if the specified particle was not found (e.g. is dead).
        /// </summary>
        /// <param name='particleID'>
        /// The particle identifier. Is included in the data associated with a particle event.  
        /// </param>
        public float GetTimeLived(uint particleID)
        {

            if (particleInfo.ContainsKey(particleID))
            {
                return particleInfo[particleID].timeLived;
            }

            return 0;
        }

        /// <summary>
        /// Get the distance traveled by a specified particle since the particle's birth.
        /// Returns zero if the specified particle was not found (e.g. is dead).
        /// </summary>
        /// <param name='particleID'>
        /// The particle identifier. Is included in the data associated with a particle event.  
        /// </param>
        public float GetDistanceTraveled(uint particleID)
        {

            if (particleInfo.ContainsKey(particleID))
            {
                return particleInfo[particleID].distanceTraveled;
            }

            return 0;
        }

        /// <summary>
        /// Get the current total velocity of the specified particle.
        /// Returns Vector3.zero if the specified particle was not found (e.g. is dead).
        /// </summary>
        /// <remarks>
        /// This method is provided primarily as a helper function when running versions of 
        /// Unity prior to 2017.3. For these versions this method uses reflection to get at the
        /// particle's hidden 'animatedVelocity' property and sums it with the public 'velocity'  
        /// property.  For version 2017.3 and later, this method simply returns the particle's public 
        /// 'totalVelocity' property.
        /// </remarks>
        /// <param name='particleID'>
        /// The particle identifier. Is included in the data associated with a particle event.  
        /// </param>
        public Vector3 GetTotalVelocity(uint particleID)
        {

            if (particleInfo.ContainsKey(particleID))
            {
                return GetParticleTotalVelocity(particleID);
            }

            return Vector3.zero;
        }

        /// <summary>
        /// Get the status of the event dispatch for the specified particle.\n
        /// true => events will be dispatched for the particle\n
        /// false => no events will be dispatched for the particle
        /// </summary>
        /// <remarks>
        /// When event dispatch is set to false for a particle the particle will still
        /// be tracked (e.g. timeLived and distanceTraveled values will continue to be
        /// calculated), but event triggers will not be evaluated.  This means dispatch can
        /// be turned on and off for a particle and event triggers will behave as expected.
        /// </remarks>
        /// <param name='particleID'>
        /// The particle identifier. Is included in the data associated with a particle event.  
        /// </param>
        public bool GetEventDispatch(uint particleID)
        {

            if (particleInfo.ContainsKey(particleID))
            {
                return particleInfo[particleID].dispatchEvents;
            }

            return false;
        }

        /// <summary>
        /// Set the status of the event dispatch for the specified particle.
        /// If set to false, event dispatch is disabled for the particle. 
        /// </summary>
        /// <remarks>
        /// When event dispatch is set to false for a particle the particle will still
        /// be tracked (e.g. timeLived and distanceTraveled values will continue to be
        /// calculated), but event triggers will not be evaluated.  This means dispatch can
        /// be turned on and off for a particle and event triggers will behave as expected.
        /// </remarks>
        /// <param name='particleID'>
        /// The particle identifier. Is included in the data associated with a particle event.  
        /// </param>
        /// <param name='dispatch'>
        /// Flag to control event dispatch for the specified particle.\n  
        ///   true => events will be dispatched for the particle\n
        ///   false => no events will be dispatched for the particle
        /// </param>
        public void SetEventDispatch(uint particleID, bool dispatch)
        {

            if (particleInfo.ContainsKey(particleID))
            {
                if (particleInfo[particleID].dispatchEvents != dispatch)
                {
                    if (dispatch)
                    {
                        numParticlesDispatchDisabled--;
                    }
                    else
                    {
                        numParticlesDispatchDisabled++;
                    }
                    particleInfo[particleID].dispatchEvents = dispatch;
                }
            }
        }

        /// <summary>
        /// Add an event handler to be invoked whenever a particle is born. 
        /// </summary>
        /// <param name='call'>
        /// The method to be invoked each time a particle is born.  
        /// </param>
        public void AddBirthEvent(UnityAction<ParticleBirthInfo> call)
        {

            birthEvent.AddListener(call);
        }

        /// <summary>
        /// Remove a non-persistent event handler from the birth event list. 
        /// Only valid for event handler methods added by calling AddBirthEvent(),
        /// not those added via the inspector.
        /// </summary>
        /// <param name='call'>
        /// The method to be removed from the birth event list.  
        /// </param>
        public void RemoveBirthEvent(UnityAction<ParticleBirthInfo> call)
        {

            birthEvent.RemoveListener(call);
        }

        /// <summary>
        /// Remove all non-persistent event handlers from the birth event list.
        /// Removes all birth event handlers added by calling AddBirthEvent(). 
        /// </summary>
        public void RemoveAllBirthEvents()
        {

            birthEvent.RemoveAllListeners();
        }

        /// <summary>
        /// Add a callback method to be invoked whenever a particle dies. 
        /// </summary>
        /// <param name='call'>
        /// The method to be invoked each time a particle dies.  
        /// </param>
        public void AddDeathEvent(UnityAction<ParticleDeathInfo> call)
        {

            deathEvent.AddListener(call);
        }

        /// <summary>
        /// Remove a non-persistent event handler from the death event list. 
        /// Only valid for event handler methods added by calling AddDeathEvent(),
        /// not those added via the inspector.
        /// </summary>
        /// <param name='call'>
        /// The method to be removed from the death event list.  
        /// </param>
        public void RemoveDeathEvent(UnityAction<ParticleDeathInfo> call)
        {

            deathEvent.RemoveListener(call);
        }

        /// <summary>
        /// Remove all non-persistent event handlers from the death event list.
        /// Removes all death event handlers added by calling AddDeathEvent().  
        /// </summary>
        public void RemoveAllDeathEvents()
        {

            deathEvent.RemoveAllListeners();
        }

        /// <summary>
        /// Adds a global TimeLived OneShot trigger. This will apply to particles associated
        /// with this particle event dispatcher.
        /// </summary>
        /// </param>
        /// <param name='tolerance'>
        /// A positive range beyond the target value in which a match with the target value
        /// can occur.  For example, if the target value is 5.0 and the tolerance is 0.1, 
        /// a time lived value in the range 5.0->5.1 will be considered a match and will cause 
        /// the event to be issued.
        /// </param>
        /// <param name='targetValue'>
        /// The value at which the event will be triggered. 
        /// </param>
        /// <param name='call'>
        /// The method to be invoked when the event is triggered.  
        /// </param>
        /// <param name='name'>
        /// A name string. Useful for debug purposes.
        /// </param>
        /// <param name='addToExisting'>
        /// Whether or not the new trigger should be added to particles that have already been
        /// emitted.
        /// 
        /// True  => add trigger to existing particles and particles emitted in the future.
        /// False => add trigger only to particles emitted in the future.
        /// </param>
        /// <returns>
        /// A trigger id to be used for API calls to interact with this specific trigger.
        /// </returns>
        public int AddGlobalTimeLivedOneShot(float tolerance, float targetValue,
            UnityAction<ParticleConditionalInfo> call, string name, bool addToExisting)
        {

            // Create a new event trigger item.
            EventTrigger newTrigger = new EventTrigger(EventTriggerType.TimeLived,
                EventTriggerMode.OneShot,
                targetValue,
                0,
                1,
                tolerance,
                null,
                call,
                name,
                GetNextTriggerUid());

            // Add this trigger to the trigger reference dictionary.
            triggerReference.Add(newTrigger.uid, newTrigger);

            AddGlobalTrigger(newTrigger, addToExisting);

            return newTrigger.uid;
        }

        /// <summary>
        /// Adds a global TimeLived RepeatByIncrement trigger. This will apply to particles associated
        /// with this particle event dispatcher.
        /// </summary>
        /// <param name='tolerance'>
        /// A positive range beyond the target value in which a match with the target value
        /// can occur.  For example, if the target value is 5.0 and the tolerance is 0.1, 
        /// a time lived value in the range 5.0->5.1 will be considered a match and will cause 
        /// the event to be issued.
        /// </param>
        /// <param name='targetValue'>
        /// The value at which the event will first be triggered. 
        /// </param>
        /// <param name='increment'>
        /// The time increment at which the event will repeat. 
        /// </param>
        /// <param name='repeatCount'>
        /// How many times the event may be triggered. Specify 0 to have it repeat indefinitely.
        /// </param>
        /// <param name='call'>
        /// The method to be invoked when the event is triggered.  
        /// </param>
        /// <param name='name'>
        /// A name string. Useful for debug purposes.
        /// </param>
        /// <param name='addToExisting'>
        /// Whether or not the new trigger should be added to particles that have already been
        /// emitted.
        /// 
        /// True  => add trigger to existing particles and particles emitted in the future.
        /// False => add trigger only to particles emitted in the future.
        /// </param>
        /// <returns>
        /// A trigger id to be used for API calls to interact with this specific trigger.
        /// </returns>
        public int AddGlobalTimeLivedRepeatByIncrement(float tolerance, float targetValue,
            float increment, uint repeatCount, UnityAction<ParticleConditionalInfo> call,
            string name, bool addToExisting)
        {

            // Create a new event trigger item.
            EventTrigger newTrigger = new EventTrigger(EventTriggerType.TimeLived,
                EventTriggerMode.RepeatByIncrement,
                targetValue,
                increment,
                repeatCount,
                tolerance,
                null,
                call,
                name,
                GetNextTriggerUid());

            // Add this trigger to the trigger reference dictionary.
            triggerReference.Add(newTrigger.uid, newTrigger);

            AddGlobalTrigger(newTrigger, addToExisting);

            return newTrigger.uid;
        }

        /// <summary>
        /// Adds a global DistanceTraveled OneShot trigger. This will apply to particles associated
        /// with this particle event dispatcher.
        /// </summary>
        /// </param>
        /// <param name='tolerance'>
        /// A positive range beyond the target value in which a match with the target value
        /// can occur.  For example, if the target value is 3.0 and the tolerance is 1.0, 
        /// a distance traveled value in the range 3.0->4.0 will be considered a match and will cause 
        /// the event to be issued.
        /// </param>
        /// <param name='targetValue'>
        /// The value at which the event will be triggered. 
        /// </param>
        /// <param name='call'>
        /// The method to be invoked when the event is triggered.  
        /// </param>
        /// <param name='name'>
        /// A name string. Useful for debug purposes.
        /// </param>
        /// <param name='addToExisting'>
        /// Whether or not the new trigger should be added to particles that have already been
        /// emitted.
        /// 
        /// True  => add trigger to existing particles and particles emitted in the future.
        /// False => add trigger only to particles emitted in the future.
        /// </param>
        /// <returns>
        /// A trigger id to be used for API calls to interact with this specific trigger.
        /// </returns>
        public int AddGlobalDistanceTraveledOneShot(float tolerance, float targetValue,
            UnityAction<ParticleConditionalInfo> call, string name, bool addToExisting)
        {

            // Create a new event trigger item.
            EventTrigger newTrigger = new EventTrigger(EventTriggerType.DistanceTraveled,
                EventTriggerMode.OneShot,
                targetValue,
                0,
                1,
                tolerance,
                null,
                call,
                name,
                GetNextTriggerUid());

            // Add this trigger to the trigger reference dictionary.
            triggerReference.Add(newTrigger.uid, newTrigger);

            AddGlobalTrigger(newTrigger, addToExisting);

            return newTrigger.uid;
        }

        /// <summary>
        /// Adds a global DistanceTraveled RepeatByIncrement trigger. This will apply to particles associated
        /// with this particle event dispatcher.
        /// </summary>
        /// <param name='tolerance'>
        /// A positive range beyond the target value in which a match with the target value
        /// can occur. For example, if the target value is 3.0 and the tolerance is 1.0, 
        /// a distance traveled value in the range 3.0->4.0 will be considered a match and will cause 
        /// the event to be issued.
        /// </param>
        /// <param name='targetValue'>
        /// The value at which the event will first be triggered. 
        /// </param>
        /// <param name='increment'>
        /// The increment at which the event will repeat. 
        /// </param>
        /// <param name='repeatCount'>
        /// How many times the event may be triggered. Specify 0 to have it repeat indefinitely.
        /// </param>
        /// <param name='call'>
        /// The method to be invoked when the event is triggered.  
        /// </param>
        /// <param name='name'>
        /// A name string. Useful for debug purposes.
        /// </param>
        /// <param name='addToExisting'>
        /// Whether or not the new trigger should be added to particles that have already been
        /// emitted.
        /// 
        /// True  => add trigger to existing particles and particles emitted in the future.
        /// False => add trigger only to particles emitted in the future.
        /// </param>
        /// <returns>
        /// A trigger id to be used for future API calls to interact with this specific trigger.
        /// </returns>
        public int AddGlobalDistanceTraveledRepeatByIncrement(float tolerance, float targetValue,
            float increment, uint repeatCount, UnityAction<ParticleConditionalInfo> call,
            string name, bool addToExisting)
        {

            // Create a new event trigger item.
            EventTrigger newTrigger = new EventTrigger(EventTriggerType.DistanceTraveled,
                EventTriggerMode.RepeatByIncrement,
                targetValue,
                increment,
                repeatCount,
                tolerance,
                null,
                call,
                name,
                GetNextTriggerUid());

            // Add this trigger to the trigger reference dictionary.
            triggerReference.Add(newTrigger.uid, newTrigger);

            AddGlobalTrigger(newTrigger, addToExisting);

            return newTrigger.uid;
        }

        /// <summary>
        /// Adds a global Size OneShot trigger. This will apply to particles associated
        /// with this particle event dispatcher.
        /// </summary>
        /// </param>
        /// <param name='tolerance'>
        /// A plus/minus range around the target value in which a match with the target value
        /// can occur.  For example, if the target value is 3.0 and the tolerance is 0.2, 
        /// a particle size in the range 2.8->3.2 will be considered a match and will cause 
        /// the event to be issued.
        /// </param>
        /// <param name='targetValue'>
        /// The value at which the event will be triggered. 
        /// </param>
        /// <param name='call'>
        /// The method to be invoked when the event is triggered.  
        /// </param>
        /// <param name='name'>
        /// A name string. Useful for debug purposes.
        /// </param>
        /// <param name='addToExisting'>
        /// Whether or not the new trigger should be added to particles that have already been
        /// emitted.
        /// 
        /// True  => add trigger to existing particles and particles emitted in the future.
        /// False => add trigger only to particles emitted in the future.
        /// </param>
        /// <returns>
        /// A trigger id to be used for API calls to interact with this specific trigger.
        /// </returns>
        public int AddGlobalSizeOneShot(float tolerance, float targetValue,
            UnityAction<ParticleConditionalInfo> call, string name, bool addToExisting)
        {

            // Create a new event trigger item.
            EventTrigger newTrigger = new EventTrigger(EventTriggerType.Size,
                EventTriggerMode.OneShot,
                targetValue,
                0,
                1,
                tolerance,
                null,
                call,
                name,
                GetNextTriggerUid());

            // Add this trigger to the trigger reference dictionary.
            triggerReference.Add(newTrigger.uid, newTrigger);

            AddGlobalTrigger(newTrigger, addToExisting);

            return newTrigger.uid;
        }

        /// <summary>
        /// Adds a global Size Repeat trigger. This will apply to particles associated
        /// with this particle event dispatcher.
        /// </summary>
        /// <param name='tolerance'>
        /// A plus/minus range around the target value in which a match with the target value
        /// can occur.  For example, if the target value is 3.0 and the tolerance is 0.2, 
        /// a particle size in the range 2.8->3.2 will be considered a match and will cause 
        /// the event to be issued.
        /// </param>
        /// <param name='targetValue'>
        /// The value at which the event will first be triggered. 
        /// </param>
        /// <param name='repeatCount'>
        /// How many times the event may be triggered. Specify 0 to have it repeat indefinitely.
        /// </param>
        /// <param name='call'>
        /// The method to be invoked when the event is triggered.  
        /// </param>
        /// <param name='name'>
        /// A name string. Useful for debug purposes.
        /// </param>
        /// <param name='addToExisting'>
        /// Whether or not the new trigger should be added to particles that have already been
        /// emitted.
        /// 
        /// True  => add trigger to existing particles and particles emitted in the future.
        /// False => add trigger only to particles emitted in the future.
        /// </param>
        /// <returns>
        /// A trigger id to be used for future API calls to interact with this specific trigger.
        /// </returns>
        public int AddGlobalSizeRepeat(float tolerance, float targetValue,
            uint repeatCount, UnityAction<ParticleConditionalInfo> call,
            string name, bool addToExisting)
        {

            // Create a new event trigger item.
            EventTrigger newTrigger = new EventTrigger(EventTriggerType.Size,
                EventTriggerMode.Repeat,
                targetValue,
                0,
                repeatCount,
                tolerance,
                null,
                call,
                name,
                GetNextTriggerUid());

            // Add this trigger to the trigger reference dictionary.
            triggerReference.Add(newTrigger.uid, newTrigger);

            AddGlobalTrigger(newTrigger, addToExisting);

            return newTrigger.uid;
        }

        /// <summary>
        /// Adds a global Size RepeatByIncrement trigger. This will apply to particles associated
        /// with this particle event dispatcher.
        /// </summary>
        /// <param name='tolerance'>
        /// A plus/minus range around the target value in which a match with the target value
        /// can occur.  For example, if the target value is 3.0 and the tolerance is 0.2, 
        /// a particle size in the range 2.8->3.2 will be considered a match and will cause 
        /// the event to be issued.
        /// </param>
        /// <param name='targetValue'>
        /// The value at which the event will first be triggered. 
        /// </param>
        /// <param name='increment'>
        /// The increment at which the event will repeat. 
        /// </param>
        /// <param name='repeatCount'>
        /// How many times the event may be triggered. Specify 0 to have it repeat indefinitely.
        /// </param>
        /// <param name='call'>
        /// The method to be invoked when the event is triggered.  
        /// </param>
        /// <param name='name'>
        /// A name string. Useful for debug purposes.
        /// </param>
        /// <param name='addToExisting'>
        /// Whether or not the new trigger should be added to particles that have already been
        /// emitted.
        /// 
        /// True  => add trigger to existing particles and particles emitted in the future.
        /// False => add trigger only to particles emitted in the future.
        /// </param>
        /// <returns>
        /// A trigger id to be used for future API calls to interact with this specific trigger.
        /// </returns>
        public int AddGlobalSizeRepeatByIncrement(float tolerance, float targetValue,
            float increment, uint repeatCount, UnityAction<ParticleConditionalInfo> call,
            string name, bool addToExisting)
        {

            // Create a new event trigger item.
            EventTrigger newTrigger = new EventTrigger(EventTriggerType.Size,
                EventTriggerMode.RepeatByIncrement,
                targetValue,
                increment,
                repeatCount,
                tolerance,
                null,
                call,
                name,
                GetNextTriggerUid());

            // Add this trigger to the trigger reference dictionary.
            triggerReference.Add(newTrigger.uid, newTrigger);

            AddGlobalTrigger(newTrigger, addToExisting);

            return newTrigger.uid;
        }

        /// <summary>
        /// Adds a global Size RepeatByDecrement trigger. This will apply to particles associated
        /// with this particle event dispatcher.
        /// </summary>
        /// <param name='tolerance'>
        /// A plus/minus range around the target value in which a match with the target value
        /// can occur.  For example, if the target value is 3.0 and the tolerance is 0.2, 
        /// a particle size in the range 2.8->3.2 will be considered a match and will cause 
        /// the event to be issued.
        /// </param>
        /// <param name='targetValue'>
        /// The value at which the event will first be triggered. 
        /// </param>
        /// <param name='decrement'>
        /// The decrement at which the event will repeat. 
        /// </param>
        /// <param name='repeatCount'>
        /// How many times the event may be triggered. Specify 0 to have it repeat indefinitely.
        /// </param>
        /// <param name='call'>
        /// The method to be invoked when the event is triggered.  
        /// </param>
        /// <param name='name'>
        /// A name string. Useful for debug purposes.
        /// </param>
        /// <param name='addToExisting'>
        /// Whether or not the new trigger should be added to particles that have already been
        /// emitted.
        /// 
        /// True  => add trigger to existing particles and particles emitted in the future.
        /// False => add trigger only to particles emitted in the future.
        /// </param>
        /// <returns>
        /// A trigger id to be used for future API calls to interact with this specific trigger.
        /// </returns>
        public int AddGlobalSizeRepeatByDecrement(float tolerance, float targetValue,
            float decrement, uint repeatCount, UnityAction<ParticleConditionalInfo> call,
            string name, bool addToExisting)
        {

            // Create a new event trigger item.
            EventTrigger newTrigger = new EventTrigger(EventTriggerType.Size,
                EventTriggerMode.RepeatByDecrement,
                targetValue,
                decrement,
                repeatCount,
                tolerance,
                null,
                call,
                name,
                GetNextTriggerUid());

            // Add this trigger to the trigger reference dictionary.
            triggerReference.Add(newTrigger.uid, newTrigger);

            AddGlobalTrigger(newTrigger, addToExisting);

            return newTrigger.uid;
        }

        /// <summary>
        /// Adds a global Speed OneShot trigger. This will apply to particles associated
        /// with this particle event dispatcher.
        /// </summary>
        /// <param name='tolerance'>
        /// A plus/minus range around the target value in which a match with the target value
        /// can occur.  For example, if the target value is 3.0 and the tolerance is 0.2, 
        /// a particle speed in the range 2.8->3.2 will be considered a match and will cause 
        /// the event to be issued.
        /// </param>
        /// <param name='targetValue'>
        /// The value at which the event will be triggered. 
        /// </param>
        /// <param name='call'>
        /// The method to be invoked when the event is triggered.  
        /// </param>
        /// <param name='name'>
        /// A name string. Useful for debug purposes.
        /// </param>
        /// <param name='addToExisting'>
        /// Whether or not the new trigger should be added to particles that have already been
        /// emitted.
        /// 
        /// True  => add trigger to existing particles and particles emitted in the future.
        /// False => add trigger only to particles emitted in the future.
        /// </param>
        /// <returns>
        /// A trigger id to be used for API calls to interact with this specific trigger.
        /// </returns>
        public int AddGlobalSpeedOneShot(float tolerance, float targetValue,
            UnityAction<ParticleConditionalInfo> call, string name, bool addToExisting)
        {

            // Create a new event trigger item.
            EventTrigger newTrigger = new EventTrigger(EventTriggerType.Speed,
                EventTriggerMode.OneShot,
                targetValue,
                0,
                1,
                tolerance,
                null,
                call,
                name,
                GetNextTriggerUid());

            // Add this trigger to the trigger reference dictionary.
            triggerReference.Add(newTrigger.uid, newTrigger);

            AddGlobalTrigger(newTrigger, addToExisting);

            return newTrigger.uid;
        }

        /// <summary>
        /// Adds a global Speed Repeat trigger. This will apply to particles associated
        /// with this particle event dispatcher.
        /// </summary>
        /// <param name='tolerance'>
        /// A plus/minus range around the target value in which a match with the target value
        /// can occur.  For example, if the target value is 3.0 and the tolerance is 0.2, 
        /// a particle size in the range 2.8->3.2 will be considered a match and will cause 
        /// the event to be issued.
        /// </param>
        /// <param name='targetValue'>
        /// The value at which the event will first be triggered. 
        /// </param>
        /// <param name='repeatCount'>
        /// How many times the event may be triggered. Specify 0 to have it repeat indefinitely.
        /// </param>
        /// <param name='call'>
        /// The method to be invoked when the event is triggered.  
        /// </param>
        /// <param name='name'>
        /// A name string. Useful for debug purposes.
        /// </param>
        /// <param name='addToExisting'>
        /// Whether or not the new trigger should be added to particles that have already been
        /// emitted.
        /// 
        /// True  => add trigger to existing particles and particles emitted in the future.
        /// False => add trigger only to particles emitted in the future.
        /// </param>
        /// <returns>
        /// A trigger id to be used for future API calls to interact with this specific trigger.
        /// </returns>
        public int AddGlobalSpeedRepeat(float tolerance, float targetValue,
            uint repeatCount, UnityAction<ParticleConditionalInfo> call,
            string name, bool addToExisting)
        {

            // Create a new event trigger item.
            EventTrigger newTrigger = new EventTrigger(EventTriggerType.Speed,
                EventTriggerMode.Repeat,
                targetValue,
                0,
                repeatCount,
                tolerance,
                null,
                call,
                name,
                GetNextTriggerUid());

            // Add this trigger to the trigger reference dictionary.
            triggerReference.Add(newTrigger.uid, newTrigger);

            AddGlobalTrigger(newTrigger, addToExisting);

            return newTrigger.uid;
        }

        /// <summary>
        /// Adds a global Speed RepeatByIncrement trigger. This will apply to particles associated
        /// with this particle event dispatcher.
        /// </summary>
        /// <param name='tolerance'>
        /// A plus/minus range around the target value in which a match with the target value
        /// can occur.  For example, if the target value is 3.0 and the tolerance is 0.2, 
        /// a particle size in the range 2.8->3.2 will be considered a match and will cause 
        /// the event to be issued.
        /// </param>
        /// <param name='targetValue'>
        /// The value at which the event will first be triggered. 
        /// </param>
        /// <param name='increment'>
        /// The increment at which the event will repeat. 
        /// </param>
        /// <param name='repeatCount'>
        /// How many times the event may be triggered. Specify 0 to have it repeat indefinitely.
        /// </param>
        /// <param name='call'>
        /// The method to be invoked when the event is triggered.  
        /// </param>
        /// <param name='name'>
        /// A name string. Useful for debug purposes.
        /// </param>
        /// <param name='addToExisting'>
        /// Whether or not the new trigger should be added to particles that have already been
        /// emitted.
        /// 
        /// True  => add trigger to existing particles and particles emitted in the future.
        /// False => add trigger only to particles emitted in the future.
        /// </param>
        /// <returns>
        /// A trigger id to be used for future API calls to interact with this specific trigger.
        /// </returns>
        public int AddGlobalSpeedRepeatByIncrement(float tolerance, float targetValue,
            float increment, uint repeatCount, UnityAction<ParticleConditionalInfo> call,
            string name, bool addToExisting)
        {

            // Create a new event trigger item.
            EventTrigger newTrigger = new EventTrigger(EventTriggerType.Speed,
                EventTriggerMode.RepeatByIncrement,
                targetValue,
                increment,
                repeatCount,
                tolerance,
                null,
                call,
                name,
                GetNextTriggerUid());

            // Add this trigger to the trigger reference dictionary.
            triggerReference.Add(newTrigger.uid, newTrigger);

            AddGlobalTrigger(newTrigger, addToExisting);

            return newTrigger.uid;
        }

        /// <summary>
        /// Adds a global Speed RepeatByDecrement trigger. This will apply to particles associated
        /// with this particle event dispatcher.
        /// </summary>
        /// <param name='tolerance'>
        /// A plus/minus range around the target value in which a match with the target value
        /// can occur.  For example, if the target value is 3.0 and the tolerance is 0.2, 
        /// a particle size in the range 2.8->3.2 will be considered a match and will cause 
        /// the event to be issued.
        /// </param>
        /// <param name='targetValue'>
        /// The value at which the event will first be triggered. 
        /// </param>
        /// <param name='decrement'>
        /// The decrement at which the event will repeat. 
        /// </param>
        /// <param name='repeatCount'>
        /// How many times the event may be triggered. Specify 0 to have it repeat indefinitely.
        /// </param>
        /// <param name='call'>
        /// The method to be invoked when the event is triggered.  
        /// </param>
        /// <param name='name'>
        /// A name string. Useful for debug purposes.
        /// </param>
        /// <param name='addToExisting'>
        /// Whether or not the new trigger should be added to particles that have already been
        /// emitted.
        /// 
        /// True  => add trigger to existing particles and particles emitted in the future.
        /// False => add trigger only to particles emitted in the future.
        /// </param>
        /// <returns>
        /// A trigger id to be used for future API calls to interact with this specific trigger.
        /// </returns>
        public int AddGlobalSpeedRepeatByDecrement(float tolerance, float targetValue,
            float decrement, uint repeatCount, UnityAction<ParticleConditionalInfo> call,
            string name, bool addToExisting)
        {

            // Create a new event trigger item.
            EventTrigger newTrigger = new EventTrigger(EventTriggerType.Speed,
                EventTriggerMode.RepeatByDecrement,
                targetValue,
                decrement,
                repeatCount,
                tolerance,
                null,
                call,
                name,
                GetNextTriggerUid());

            // Add this trigger to the trigger reference dictionary.
            triggerReference.Add(newTrigger.uid, newTrigger);

            AddGlobalTrigger(newTrigger, addToExisting);

            return newTrigger.uid;
        }

        /// <summary>
        /// Adds a global RemainingLifetime OneShot trigger. This will apply to particles associated
        /// with this particle event dispatcher.
        /// </summary>
        /// </param>
        /// <param name='tolerance'>
        /// A negative range below the target value in which a match with the target value
        /// can occur.  For example, if the target value is 7.0 and the tolerance is 0.1, 
        /// a remaining lifetime value in the range 7.0->6.9 will be considered a match and will cause 
        /// the event to be issued.
        /// </param>
        /// <param name='targetValue'>
        /// The value at which the event will be triggered. 
        /// </param>
        /// <param name='call'>
        /// The method to be invoked when the event is triggered.  
        /// </param>
        /// <param name='name'>
        /// A name string. Useful for debug purposes.
        /// </param>
        /// <param name='addToExisting'>
        /// Whether or not the new trigger should be added to particles that have already been
        /// emitted.
        /// 
        /// True  => add trigger to existing particles and particles emitted in the future.
        /// False => add trigger only to particles emitted in the future.
        /// </param>
        /// <returns>
        /// A trigger id to be used for API calls to interact with this specific trigger.
        /// </returns>
        public int AddGlobalRemainingLifetimeOneShot(float tolerance, float targetValue,
            UnityAction<ParticleConditionalInfo> call, string name, bool addToExisting)
        {

            // Create a new event trigger item.
            EventTrigger newTrigger = new EventTrigger(EventTriggerType.RemainingLifetime,
                EventTriggerMode.OneShot,
                targetValue,
                0,
                1,
                tolerance,
                null,
                call,
                name,
                GetNextTriggerUid());

            // Add this trigger to the trigger reference dictionary.
            triggerReference.Add(newTrigger.uid, newTrigger);

            AddGlobalTrigger(newTrigger, addToExisting);

            return newTrigger.uid;
        }

        /// <summary>
        /// Adds a global RemainingLifetime RepeatByDecrement trigger. This will apply to particles associated
        /// with this particle event dispatcher.
        /// </summary>
        /// <param name='tolerance'>
        /// A negative range below the target value in which a match with the target value
        /// can occur. For example, if the target value is 7.0 and the tolerance is 0.1, 
        /// a remaining lifetime value in the range 7.0->6.9 will be considered a match and will cause 
        /// the event to be issued.
        /// </param>
        /// <param name='targetValue'>
        /// The value at which the event will first be triggered. 
        /// </param>
        /// <param name='decrement'>
        /// The decrement at which the event will repeat. 
        /// </param>
        /// <param name='repeatCount'>
        /// How many times the event may be triggered. Specify 0 to have it repeat indefinitely.
        /// </param>
        /// <param name='call'>
        /// The method to be invoked when the event is triggered.  
        /// </param>
        /// <param name='name'>
        /// A name string. Useful for debug purposes.
        /// </param>
        /// <param name='addToExisting'>
        /// Whether or not the new trigger should be added to particles that have already been
        /// emitted.
        /// 
        /// True  => add trigger to existing particles and particles emitted in the future.
        /// False => add trigger only to particles emitted in the future.
        /// </param>
        /// <returns>
        /// A trigger id to be used for future API calls to interact with this specific trigger.
        /// </returns>
        public int AddGlobalRemainingLifetimeRepeatByDecrement(float tolerance, float targetValue,
            float decrement, uint repeatCount, UnityAction<ParticleConditionalInfo> call,
            string name, bool addToExisting)
        {

            // Create a new event trigger item.
            EventTrigger newTrigger = new EventTrigger(EventTriggerType.RemainingLifetime,
                EventTriggerMode.RepeatByDecrement,
                targetValue,
                decrement,
                repeatCount,
                tolerance,
                null,
                call,
                name,
                GetNextTriggerUid());

            // Add this trigger to the trigger reference dictionary.
            triggerReference.Add(newTrigger.uid, newTrigger);

            AddGlobalTrigger(newTrigger, addToExisting);

            return newTrigger.uid;
        }

        /// <summary>
        /// Adds a global DistanceTo OneShot trigger. This will apply to particles associated
        /// with this particle event dispatcher.
        /// </summary>
        /// <param name='tolerance'>
        /// A plus/minus range around the target value in which a match with the target value
        /// can occur.  For example, if the target value is 10.0 and the tolerance is 0.1, 
        /// a particle distance in the range 9.9->10.1 will be considered a match and will cause 
        /// the event to be issued.
        /// </param>
        /// <param name='targetValue'>
        /// The value at which the event will be triggered. 
        /// </param>
        /// <param name='targetTransform'>
        /// A reference to a transform which serves as the target for measuring the distance to
        /// the particle.
        /// </param>
        /// <param name='call'>
        /// The method to be invoked when the event is triggered.  
        /// </param>
        /// <param name='name'>
        /// A name string. Useful for debug purposes.
        /// </param>
        /// <param name='addToExisting'>
        /// Whether or not the new trigger should be added to particles that have already been
        /// emitted.
        /// 
        /// True  => add trigger to existing particles and particles emitted in the future.
        /// False => add trigger only to particles emitted in the future.
        /// </param>
        /// <returns>
        /// A trigger id to be used for API calls to interact with this specific trigger.
        /// </returns>
        public int AddGlobalDistanceToOneShot(float tolerance, float targetValue, Transform targetTransform,
            UnityAction<ParticleConditionalInfo> call, string name, bool addToExisting)
        {

            // Create a new event trigger item.
            EventTrigger newTrigger = new EventTrigger(EventTriggerType.DistanceTo,
                EventTriggerMode.OneShot,
                targetValue,
                0,
                1,
                tolerance,
                targetTransform,
                call,
                name,
                GetNextTriggerUid());

            // Add this trigger to the trigger reference dictionary.
            triggerReference.Add(newTrigger.uid, newTrigger);

            AddGlobalTrigger(newTrigger, addToExisting);

            return newTrigger.uid;
        }

        /// <summary>
        /// Adds a global DistanceTo Repeat trigger. This will apply to particles associated
        /// with this particle event dispatcher.
        /// </summary>
        /// <param name='tolerance'>
        /// A plus/minus range around the target value in which a match with the target value
        /// can occur.  For example, if the target value is 3.0 and the tolerance is 0.2, 
        /// a distance in the range 2.8->3.2 will be considered a match and will cause 
        /// the event to be issued.
        /// </param>
        /// <param name='targetValue'>
        /// The value at which the event will first be triggered. 
        /// </param>
        /// <param name='targetTransform'>
        /// A reference to a transform which serves as the target for measuring the distance to
        /// the particle.
        /// </param>
        /// <param name='repeatCount'>
        /// How many times the event may be triggered. Specify 0 to have it repeat indefinitely.
        /// </param>
        /// <param name='call'>
        /// The method to be invoked when the event is triggered.  
        /// </param>
        /// <param name='name'>
        /// A name string. Useful for debug purposes.
        /// </param>
        /// <param name='addToExisting'>
        /// Whether or not the new trigger should be added to particles that have already been
        /// emitted.
        /// 
        /// True  => add trigger to existing particles and particles emitted in the future.
        /// False => add trigger only to particles emitted in the future.
        /// </param>
        /// <returns>
        /// A trigger id to be used for future API calls to interact with this specific trigger.
        /// </returns>
        public int AddGlobalDistanceToRepeat(float tolerance, float targetValue, Transform targetTransform,
            uint repeatCount, UnityAction<ParticleConditionalInfo> call,
            string name, bool addToExisting)
        {

            // Create a new event trigger item.
            EventTrigger newTrigger = new EventTrigger(EventTriggerType.DistanceTo,
                EventTriggerMode.Repeat,
                targetValue,
                0,
                repeatCount,
                tolerance,
                targetTransform,
                call,
                name,
                GetNextTriggerUid());

            // Add this trigger to the trigger reference dictionary.
            triggerReference.Add(newTrigger.uid, newTrigger);

            AddGlobalTrigger(newTrigger, addToExisting);

            return newTrigger.uid;
        }

        /// <summary>
        /// Adds a global Size RepeatByIncrement trigger. This will apply to particles associated
        /// with this particle event dispatcher.
        /// </summary>
        /// <param name='tolerance'>
        /// A plus/minus range around the target value in which a match with the target value
        /// can occur.  For example, if the target value is 3.0 and the tolerance is 0.2, 
        /// a particle size in the range 2.8->3.2 will be considered a match and will cause 
        /// the event to be issued.
        /// </param>
        /// <param name='targetValue'>
        /// The value at which the event will first be triggered. 
        /// </param>
        /// <param name='targetTransform'>
        /// A reference to a transform which serves as the target for measuring the distance to
        /// the particle.
        /// </param>
        /// <param name='increment'>
        /// The increment at which the event will repeat. 
        /// </param>
        /// <param name='repeatCount'>
        /// How many times the event may be triggered. Specify 0 to have it repeat indefinitely.
        /// </param>
        /// <param name='call'>
        /// The method to be invoked when the event is triggered.  
        /// </param>
        /// <param name='name'>
        /// A name string. Useful for debug purposes.
        /// </param>
        /// <param name='addToExisting'>
        /// Whether or not the new trigger should be added to particles that have already been
        /// emitted.
        /// 
        /// True  => add trigger to existing particles and particles emitted in the future.
        /// False => add trigger only to particles emitted in the future.
        /// </param>
        /// <returns>
        /// A trigger id to be used for future API calls to interact with this specific trigger.
        /// </returns>
        public int AddGlobalDistanceToRepeatByIncrement(float tolerance, float targetValue, Transform targetTransform,
            float increment, uint repeatCount, UnityAction<ParticleConditionalInfo> call,
            string name, bool addToExisting)
        {

            // Create a new event trigger item.
            EventTrigger newTrigger = new EventTrigger(EventTriggerType.DistanceTo,
                EventTriggerMode.RepeatByIncrement,
                targetValue,
                increment,
                repeatCount,
                tolerance,
                targetTransform,
                call,
                name,
                GetNextTriggerUid());

            // Add this trigger to the trigger reference dictionary.
            triggerReference.Add(newTrigger.uid, newTrigger);

            AddGlobalTrigger(newTrigger, addToExisting);

            return newTrigger.uid;
        }

        /// <summary>
        /// Adds a global Size RepeatByDecrement trigger. This will apply to particles associated
        /// with this particle event dispatcher.
        /// </summary>
        /// <param name='tolerance'>
        /// A plus/minus range around the target value in which a match with the target value
        /// can occur.  For example, if the target value is 3.0 and the tolerance is 0.2, 
        /// a particle size in the range 2.8->3.2 will be considered a match and will cause 
        /// the event to be issued.
        /// </param>
        /// <param name='targetValue'>
        /// The value at which the event will first be triggered. 
        /// </param>
        /// <param name='targetTransform'>
        /// A reference to a transform which serves as the target for measuring the distance to
        /// the particle.
        /// </param>
        /// <param name='decrement'>
        /// The decrement at which the event will repeat. 
        /// </param>
        /// <param name='repeatCount'>
        /// How many times the event may be triggered. Specify 0 to have it repeat indefinitely.
        /// </param>
        /// <param name='call'>
        /// The method to be invoked when the event is triggered.  
        /// </param>
        /// <param name='name'>
        /// A name string. Useful for debug purposes.
        /// </param>
        /// <param name='addToExisting'>
        /// Whether or not the new trigger should be added to particles that have already been
        /// emitted.
        /// 
        /// True  => add trigger to existing particles and particles emitted in the future.
        /// False => add trigger only to particles emitted in the future.
        /// </param>
        /// <returns>
        /// A trigger id to be used for future API calls to interact with this specific trigger.
        /// </returns>
        public int AddGlobalDistanceToRepeatByDecrement(float tolerance, float targetValue, Transform targetTransform,
            float decrement, uint repeatCount, UnityAction<ParticleConditionalInfo> call,
            string name, bool addToExisting)
        {

            // Create a new event trigger item.
            EventTrigger newTrigger = new EventTrigger(EventTriggerType.DistanceTo,
                EventTriggerMode.RepeatByDecrement,
                targetValue,
                decrement,
                repeatCount,
                tolerance,
                targetTransform,
                call,
                name,
                GetNextTriggerUid());

            // Add this trigger to the trigger reference dictionary.
            triggerReference.Add(newTrigger.uid, newTrigger);

            AddGlobalTrigger(newTrigger, addToExisting);

            return newTrigger.uid;
        }

        /// <summary>
        /// Adds a global Frame trigger. This will apply to all particles associated
        /// with this particle event dispatcher. This event will be dispatched every frame.
        /// There is no mode associated with Frame triggers since they unconditionally 
        /// trigger every frame as long as dispatch is enabled.
        /// </summary>
        /// <param name='call'>
        /// The method to be invoked when the event is triggered.  
        /// </param>
        /// <param name='name'>
        /// A name string. Useful for debug purposes.
        /// </param>
        /// <param name='addToExisting'>
        /// Whether or not the new trigger should be added to particles that have already been
        /// emitted.
        /// 
        /// True  => add trigger to existing particles and particles emitted in the future.
        /// False => add trigger only to particles emitted in the future.
        /// </param>
        /// <returns>
        /// A trigger id to be used for future API calls to interact with this specific trigger.
        /// </returns>
        public int AddGlobalFrame(UnityAction<ParticleConditionalInfo> call,
            string name, bool addToExisting)
        {

            // Create a new event trigger item.
            EventTrigger newTrigger = new EventTrigger(EventTriggerType.Frame,
                EventTriggerMode.Repeat,
                0,
                0,
                0,
                0,
                null,
                call,
                name,
                GetNextTriggerUid());

            // Add this trigger to the trigger reference dictionary.
            triggerReference.Add(newTrigger.uid, newTrigger);

            AddGlobalTrigger(newTrigger, addToExisting);

            return newTrigger.uid;
        }

        /// <summary>
        /// Adds a global Custom trigger. This will apply to particles associated
        /// with this particle event dispatcher. There is no mode associated with
        /// Custom triggers since their behavior is determined by the specified 
        /// custom evaluator.
        /// </summary>
        /// <param name='evaluator'>
        /// The object-method to be invoked that evaluates whether or not the event
        /// should be triggered. This method will be called every frame for every particle
        /// with dispatch enabled. Bear this in mind when considering the performance 
        /// aspects of the evaluator method.
        /// 
        /// The evaluator must set the CustomTriggerInfo 'doTrigger' property to true 
        /// to cause the trigger to dispatch the event.
        /// </param>
        /// <param name='call'>
        /// The object-method to be invoked when the event is triggered.  
        /// </param>
        /// <param name='name'>
        /// A name string. Useful for debug purposes.
        /// </param>
        /// <param name='addToExisting'>
        /// Whether or not the new trigger should be added to particles that have already been
        /// emitted.
        /// 
        /// True  => add trigger to existing particles and particles emitted in the future.
        /// False => add trigger only to particles emitted in the future.
        /// </param>
        /// <returns>
        /// A trigger id to be used for API calls to interact with this specific trigger.
        /// </returns>
        public int AddGlobalCustom(UnityAction<CustomTriggerInfo> evaluator,
            UnityAction<ParticleConditionalInfo> call, string name, bool addToExisting)
        {

            // Create a new event trigger item.
            EventTrigger newTrigger = new EventTrigger(EventTriggerType.Custom,
                EventTriggerMode.None,
                evaluator,
                call,
                name,
                GetNextTriggerUid());

            // Add this trigger to the trigger reference dictionary.
            triggerReference.Add(newTrigger.uid, newTrigger);

            AddGlobalTrigger(newTrigger, addToExisting);

            return newTrigger.uid;
        }


        /// <summary>
        /// Removes a global conditional trigger. The trigger to be removed is specified by passing
        /// in its uid. The trigger uid is returned when it is created.
        /// </summary>
        /// <remarks>
        /// Any non-persistent event listeners associated with the global trigger will also be removed 
        /// so that memory associated with them can be reclaimed.
        /// </remarks>
        /// <param name='uid'>
        /// The uid for the trigger to remove.
        /// </param>
        /// <param name='removeFromExisting'>
        /// Whether or not the trigger should be removed from particles that have already been
        /// emitted.
        /// 
        /// True  => remove trigger from existing particles and all future particles.
        /// False => future particles will no have this trigger, but existing particles are unaffected.
        /// </param>
        public void RemoveGlobalTrigger(int uid, bool removeFromExisting)
        {

            // Find the trigger in the global triggers list of the dispatcher.
            EventTrigger match = globalTriggers.Find(n => (n.uid == uid));

            if (match != null)
            {

                // Remove from the dispatcher global triggers list.
                globalTriggers.Remove(match);

                if (removeFromExisting)
                {
                    // Remove from all existing particles.
                    RemoveGlobalTriggerFromExistingParticles(uid);
                }
            }

        }

        /// <summary>
        /// Adds a particle TimeLived OneShot trigger. This will apply only to the specified
        /// particle.
        /// </summary>
        /// <param name='particleID'>
        /// The id of the particle to which the event trigger will be added.
        /// </param>
        /// <param name='tolerance'>
        /// A positive range beyond the target value in which a match with the target value
        /// can occur.  For example, if the target value is 5.0 and the tolerance is 0.1, 
        /// a time lived value in the range 5.0->5.1 will be considered a match and will cause 
        /// the event to be issued.
        /// </param>
        /// <param name='targetValue'>
        /// The value at which the event will be triggered. 
        /// </param>
        /// <param name='call'>
        /// The method to be invoked when the event is triggered.  
        /// </param>
        /// <param name='name'>
        /// A name string. Useful for debug purposes.
        /// </param>
        /// <returns>
        /// A trigger id to be used for API calls to interact with this specific trigger.
        /// </returns>
        public int AddParticleTimeLivedOneShot(uint particleID, float tolerance, float targetValue,
            UnityAction<ParticleConditionalInfo> call, string name)
        {

            // Create a new event trigger item.
            EventTrigger newTrigger = new EventTrigger(EventTriggerType.TimeLived,
                EventTriggerMode.OneShot,
                targetValue,
                0,
                1,
                tolerance,
                null,
                call,
                name,
                GetNextTriggerUid());

            // Add this trigger to the trigger reference dictionary.
            triggerReference.Add(newTrigger.uid, newTrigger);

            AddParticleTrigger(particleID, newTrigger, false);

            return newTrigger.uid;
        }

        /// <summary>
        /// Adds a particle TimeLived RepeatByIncrement trigger. This will apply only to the specified
        /// particle.
        /// </summary>
        /// <param name='particleID'>
        /// The id of the particle to which the event trigger will be added.
        /// </param>
        /// <param name='tolerance'>
        /// A positive range beyond the target value in which a match with the target value
        /// can occur.  For example, if the target value is 5.0 and the tolerance is 0.1, 
        /// a time lived value in the range 5.0->5.1 will be considered a match and will cause 
        /// the event to be issued.
        /// </param>
        /// <param name='targetValue'>
        /// The value at which the event will first be triggered. 
        /// </param>
        /// <param name='increment'>
        /// The time increment at which the event will repeat. 
        /// </param>
        /// <param name='repeatCount'>
        /// How many times the event may be triggered. Specify 0 to have it repeat indefinitely.
        /// </param>
        /// <param name='call'>
        /// The method to be invoked when the event is triggered.  
        /// </param>
        /// <param name='name'>
        /// A name string. Useful for debug purposes.
        /// </param>
        /// <returns>
        /// A trigger id to be used for API calls to interact with this specific trigger.
        /// </returns>
        public int AddParticleTimeLivedRepeatByIncrement(uint particleID, float tolerance, float targetValue,
            float increment, uint repeatCount, UnityAction<ParticleConditionalInfo> call,
            string name)
        {

            // Create a new event trigger item.
            EventTrigger newTrigger = new EventTrigger(EventTriggerType.TimeLived,
                EventTriggerMode.RepeatByIncrement,
                targetValue,
                increment,
                repeatCount,
                tolerance,
                null,
                call,
                name,
                GetNextTriggerUid());

            // Add this trigger to the trigger reference dictionary.
            triggerReference.Add(newTrigger.uid, newTrigger);

            AddParticleTrigger(particleID, newTrigger, false);

            return newTrigger.uid;
        }


        /// <summary>
        /// Adds a particle DistanceTraveled OneShot trigger. This will apply only to the specified
        /// particle.
        /// </summary>
        /// <param name='particleID'>
        /// The id of the particle to which the event trigger will be added.
        /// </param>
        /// <param name='tolerance'>
        /// A positive range beyond the target value in which a match with the target value
        /// can occur.  For example, if the target value is 5.0 and the tolerance is 0.1, 
        /// a distance traveled value in the range 5.0->5.1 will be considered a match and will cause 
        /// the event to be issued.
        /// </param>
        /// <param name='targetValue'>
        /// The value at which the event will be triggered. 
        /// </param>
        /// <param name='call'>
        /// The method to be invoked when the event is triggered.  
        /// </param>
        /// <param name='name'>
        /// A name string. Useful for debug purposes.
        /// </param>
        /// <returns>
        /// A trigger id to be used for API calls to interact with this specific trigger.
        /// </returns>
        public int AddParticleDistanceTraveledOneShot(uint particleID, float tolerance, float targetValue,
            UnityAction<ParticleConditionalInfo> call, string name)
        {

            // Create a new event trigger item.
            EventTrigger newTrigger = new EventTrigger(EventTriggerType.DistanceTraveled,
                EventTriggerMode.OneShot,
                targetValue,
                0,
                1,
                tolerance,
                null,
                call,
                name,
                GetNextTriggerUid());

            // Add this trigger to the trigger reference dictionary.
            triggerReference.Add(newTrigger.uid, newTrigger);

            AddParticleTrigger(particleID, newTrigger, false);

            return newTrigger.uid;
        }

        /// <summary>
        /// Adds a particle DistanceTraveled RepeatByIncrement trigger. 
        /// This will apply only to the specified particle.
        /// </summary>
        /// <param name='particleID'>
        /// The id of the particle to which the event trigger will be added.
        /// </param>
        /// <param name='tolerance'>
        /// A positive range beyond the target value in which a match with the target value
        /// can occur.  For example, if the target value is 5.0 and the tolerance is 0.1, 
        /// a distance traveled value in the range 5.0->5.1 will be considered a match and will cause 
        /// the event to be issued.
        /// </param>
        /// <param name='targetValue'>
        /// The value at which the event will first be triggered. 
        /// </param>
        /// <param name='increment'>
        /// The distance increment at which the event will repeat. 
        /// </param>
        /// <param name='repeatCount'>
        /// How many times the event may be triggered. Specify 0 to have it repeat indefinitely.
        /// </param>
        /// <param name='call'>
        /// The method to be invoked when the event is triggered.  
        /// </param>
        /// <param name='name'>
        /// A name string. Useful for debug purposes.
        /// </param>
        /// <returns>
        /// A trigger id to be used for API calls to interact with this specific trigger.
        /// </returns>
        public int AddParticleDistanceTraveledRepeatByIncrement(uint particleID, float tolerance, float targetValue,
            float increment, uint repeatCount, UnityAction<ParticleConditionalInfo> call,
            string name)
        {

            // Create a new event trigger item.
            EventTrigger newTrigger = new EventTrigger(EventTriggerType.DistanceTraveled,
                EventTriggerMode.RepeatByIncrement,
                targetValue,
                increment,
                repeatCount,
                tolerance,
                null,
                call,
                name,
                GetNextTriggerUid());

            // Add this trigger to the trigger reference dictionary.
            triggerReference.Add(newTrigger.uid, newTrigger);

            AddParticleTrigger(particleID, newTrigger, false);

            return newTrigger.uid;
        }

        /// <summary>
        /// Adds a particle Size OneShot trigger. 
        /// This will apply only to the specified particle.
        /// </summary>
        /// <param name='particleID'>
        /// The id of the particle to which the event trigger will be added.
        /// </param>
        /// <param name='tolerance'>
        /// A plus/minus range around the target value in which a match with the target value
        /// can occur.  For example, if the target value is 3.0 and the tolerance is 0.2, 
        /// a particle size in the range 2.8->3.2 will be considered a match and will cause 
        /// the event to be issued.
        /// </param>
        /// <param name='targetValue'>
        /// The value at which the event will be triggered. 
        /// </param>
        /// <param name='call'>
        /// The method to be invoked when the event is triggered.  
        /// </param>
        /// <param name='name'>
        /// A name string. Useful for debug purposes.
        /// </param>
        /// <returns>
        /// A trigger id to be used for API calls to interact with this specific trigger.
        /// </returns>
        public int AddParticleSizeOneShot(uint particleID, float tolerance, float targetValue,
            UnityAction<ParticleConditionalInfo> call, string name)
        {

            // Create a new event trigger item.
            EventTrigger newTrigger = new EventTrigger(EventTriggerType.Size,
                EventTriggerMode.OneShot,
                targetValue,
                0,
                1,
                tolerance,
                null,
                call,
                name,
                GetNextTriggerUid());

            // Add this trigger to the trigger reference dictionary.
            triggerReference.Add(newTrigger.uid, newTrigger);

            AddParticleTrigger(particleID, newTrigger, false);

            return newTrigger.uid;
        }

        /// <summary>
        /// Adds a particle Size Repeat trigger.
        /// This will apply only to the specified particle.
        /// </summary>
        /// <param name='particleID'>
        /// The id of the particle to which the event trigger will be added.
        /// </param>
        /// <param name='tolerance'>
        /// A plus/minus range around the target value in which a match with the target value
        /// can occur.  For example, if the target value is 3.0 and the tolerance is 0.2, 
        /// a particle size in the range 2.8->3.2 will be considered a match and will cause 
        /// the event to be issued.
        /// </param>
        /// <param name='targetValue'>
        /// The value at which the event will first be triggered. 
        /// </param>
        /// <param name='repeatCount'>
        /// How many times the event may be triggered. Specify 0 to have it repeat indefinitely.
        /// </param>
        /// <param name='call'>
        /// The method to be invoked when the event is triggered.  
        /// </param>
        /// <param name='name'>
        /// A name string. Useful for debug purposes.
        /// </param>
        /// <returns>
        /// A trigger id to be used for future API calls to interact with this specific trigger.
        /// </returns>
        public int AddParticleSizeRepeat(uint particleID, float tolerance, float targetValue,
            uint repeatCount, UnityAction<ParticleConditionalInfo> call,
            string name)
        {

            // Create a new event trigger item.
            EventTrigger newTrigger = new EventTrigger(EventTriggerType.Size,
                EventTriggerMode.Repeat,
                targetValue,
                0,
                repeatCount,
                tolerance,
                null,
                call,
                name,
                GetNextTriggerUid());

            // Add this trigger to the trigger reference dictionary.
            triggerReference.Add(newTrigger.uid, newTrigger);

            AddParticleTrigger(particleID, newTrigger, false);

            return newTrigger.uid;
        }

        /// <summary>
        /// Adds a particle Size RepeatByIncrement trigger.
        /// This will apply only to the specified particle.
        /// </summary>
        /// <param name='particleID'>
        /// The id of the particle to which the event trigger will be added.
        /// </param>
        /// <param name='tolerance'>
        /// A plus/minus range around the target value in which a match with the target value
        /// can occur.  For example, if the target value is 3.0 and the tolerance is 0.2, 
        /// a particle size in the range 2.8->3.2 will be considered a match and will cause 
        /// the event to be issued.
        /// </param>
        /// <param name='targetValue'>
        /// The value at which the event will first be triggered. 
        /// </param>
        /// <param name='increment'>
        /// The increment at which the event will repeat. 
        /// </param>
        /// <param name='repeatCount'>
        /// How many times the event may be triggered. Specify 0 to have it repeat indefinitely.
        /// </param>
        /// <param name='call'>
        /// The method to be invoked when the event is triggered.  
        /// </param>
        /// <param name='name'>
        /// A name string. Useful for debug purposes.
        /// </param>
        /// <returns>
        /// A trigger id to be used for future API calls to interact with this specific trigger.
        /// </returns>
        public int AddParticleSizeRepeatByIncrement(uint particleID, float tolerance, float targetValue,
            float increment, uint repeatCount, UnityAction<ParticleConditionalInfo> call,
            string name)
        {

            // Create a new event trigger item.
            EventTrigger newTrigger = new EventTrigger(EventTriggerType.Size,
                EventTriggerMode.RepeatByIncrement,
                targetValue,
                increment,
                repeatCount,
                tolerance,
                null,
                call,
                name,
                GetNextTriggerUid());

            // Add this trigger to the trigger reference dictionary.
            triggerReference.Add(newTrigger.uid, newTrigger);

            AddParticleTrigger(particleID, newTrigger, false);

            return newTrigger.uid;
        }

        /// <summary>
        /// Adds a particle Size RepeatByDecrement trigger.
        /// This will apply only to the specified particle.
        /// </summary>
        /// <param name='particleID'>
        /// The id of the particle to which the event trigger will be added.
        /// </param>
        /// <param name='tolerance'>
        /// A plus/minus range around the target value in which a match with the target value
        /// can occur.  For example, if the target value is 3.0 and the tolerance is 0.2, 
        /// a particle size in the range 2.8->3.2 will be considered a match and will cause 
        /// the event to be issued.
        /// </param>
        /// <param name='targetValue'>
        /// The value at which the event will first be triggered. 
        /// </param>
        /// <param name='decrement'>
        /// The decrement at which the event will repeat. 
        /// </param>
        /// <param name='repeatCount'>
        /// How many times the event may be triggered. Specify 0 to have it repeat indefinitely.
        /// </param>
        /// <param name='call'>
        /// The method to be invoked when the event is triggered.  
        /// </param>
        /// <param name='name'>
        /// A name string. Useful for debug purposes.
        /// </param>
        /// <returns>
        /// A trigger id to be used for future API calls to interact with this specific trigger.
        /// </returns>
        public int AddParticleSizeRepeatByDecrement(uint particleID, float tolerance, float targetValue,
            float decrement, uint repeatCount, UnityAction<ParticleConditionalInfo> call,
            string name)
        {

            // Create a new event trigger item.
            EventTrigger newTrigger = new EventTrigger(EventTriggerType.Size,
                EventTriggerMode.RepeatByDecrement,
                targetValue,
                decrement,
                repeatCount,
                tolerance,
                null,
                call,
                name,
                GetNextTriggerUid());

            // Add this trigger to the trigger reference dictionary.
            triggerReference.Add(newTrigger.uid, newTrigger);

            AddParticleTrigger(particleID, newTrigger, false);

            return newTrigger.uid;
        }


        /// <summary>
        /// Adds a particle Speed OneShot trigger. 
        /// This will apply only to the specified particle.
        /// </summary>
        /// <param name='particleID'>
        /// The id of the particle to which the event trigger will be added.
        /// </param>
        /// <param name='tolerance'>
        /// A plus/minus range around the target value in which a match with the target value
        /// can occur.  For example, if the target value is 3.0 and the tolerance is 0.2, 
        /// a particle speed in the range 2.8->3.2 will be considered a match and will cause 
        /// the event to be issued.
        /// </param>
        /// <param name='targetValue'>
        /// The value at which the event will be triggered. 
        /// </param>
        /// <param name='call'>
        /// The method to be invoked when the event is triggered.  
        /// </param>
        /// <param name='name'>
        /// A name string. Useful for debug purposes.
        /// </param>
        /// <returns>
        /// A trigger id to be used for API calls to interact with this specific trigger.
        /// </returns>
        public int AddParticleSpeedOneShot(uint particleID, float tolerance, float targetValue,
            UnityAction<ParticleConditionalInfo> call, string name)
        {

            // Create a new event trigger item.
            EventTrigger newTrigger = new EventTrigger(EventTriggerType.Speed,
                EventTriggerMode.OneShot,
                targetValue,
                0,
                1,
                tolerance,
                null,
                call,
                name,
                GetNextTriggerUid());

            // Add this trigger to the trigger reference dictionary.
            triggerReference.Add(newTrigger.uid, newTrigger);

            AddParticleTrigger(particleID, newTrigger, false);

            return newTrigger.uid;
        }

        /// <summary>
        /// Adds a particle Speed Repeat trigger.
        /// This will apply only to the specified particle.
        /// </summary>
        /// <param name='particleID'>
        /// The id of the particle to which the event trigger will be added.
        /// </param>
        /// <param name='tolerance'>
        /// A plus/minus range around the target value in which a match with the target value
        /// can occur.  For example, if the target value is 3.0 and the tolerance is 0.2, 
        /// a particle speed in the range 2.8->3.2 will be considered a match and will cause 
        /// the event to be issued.
        /// </param>
        /// <param name='targetValue'>
        /// The value at which the event will first be triggered. 
        /// </param>
        /// <param name='repeatCount'>
        /// How many times the event may be triggered. Specify 0 to have it repeat indefinitely.
        /// </param>
        /// <param name='call'>
        /// The method to be invoked when the event is triggered.  
        /// </param>
        /// <param name='name'>
        /// A name string. Useful for debug purposes.
        /// </param>
        /// <returns>
        /// A trigger id to be used for future API calls to interact with this specific trigger.
        /// </returns>
        public int AddParticleSpeedRepeat(uint particleID, float tolerance, float targetValue,
            uint repeatCount, UnityAction<ParticleConditionalInfo> call,
            string name)
        {

            // Create a new event trigger item.
            EventTrigger newTrigger = new EventTrigger(EventTriggerType.Speed,
                EventTriggerMode.Repeat,
                targetValue,
                0,
                repeatCount,
                tolerance,
                null,
                call,
                name,
                GetNextTriggerUid());

            // Add this trigger to the trigger reference dictionary.
            triggerReference.Add(newTrigger.uid, newTrigger);

            AddParticleTrigger(particleID, newTrigger, false);

            return newTrigger.uid;
        }

        /// <summary>
        /// Adds a particle Speed RepeatByIncrement trigger.
        /// This will apply only to the specified particle.
        /// </summary>
        /// <param name='particleID'>
        /// The id of the particle to which the event trigger will be added.
        /// </param>
        /// <param name='tolerance'>
        /// A plus/minus range around the target value in which a match with the target value
        /// can occur. For example, if the target value is 3.0 and the tolerance is 0.2, 
        /// a particle speed in the range 2.8->3.2 will be considered a match and will cause 
        /// the event to be issued.
        /// </param>
        /// <param name='targetValue'>
        /// The value at which the event will first be triggered. 
        /// </param>
        /// <param name='increment'>
        /// The increment at which the event will repeat. 
        /// </param>
        /// <param name='repeatCount'>
        /// How many times the event may be triggered. Specify 0 to have it repeat indefinitely.
        /// </param>
        /// <param name='call'>
        /// The method to be invoked when the event is triggered.  
        /// </param>
        /// <param name='name'>
        /// A name string. Useful for debug purposes.
        /// </param>
        /// <returns>
        /// A trigger id to be used for future API calls to interact with this specific trigger.
        /// </returns>
        public int AddParticleSpeedRepeatByIncrement(uint particleID, float tolerance, float targetValue,
            float increment, uint repeatCount, UnityAction<ParticleConditionalInfo> call,
            string name)
        {

            // Create a new event trigger item.
            EventTrigger newTrigger = new EventTrigger(EventTriggerType.Speed,
                EventTriggerMode.RepeatByIncrement,
                targetValue,
                increment,
                repeatCount,
                tolerance,
                null,
                call,
                name,
                GetNextTriggerUid());

            // Add this trigger to the trigger reference dictionary.
            triggerReference.Add(newTrigger.uid, newTrigger);

            AddParticleTrigger(particleID, newTrigger, false);

            return newTrigger.uid;
        }

        /// <summary>
        /// Adds a particle Speed RepeatByDecrement trigger.
        /// This will apply only to the specified particle.
        /// </summary>
        /// <param name='particleID'>
        /// The id of the particle to which the event trigger will be added.
        /// </param>
        /// <param name='tolerance'>
        /// A plus/minus range around the target value in which a match with the target value
        /// can occur.  For example, if the target value is 3.0 and the tolerance is 0.2, 
        /// a particle speed in the range 2.8->3.2 will be considered a match and will cause 
        /// the event to be issued.
        /// </param>
        /// <param name='targetValue'>
        /// The value at which the event will first be triggered. 
        /// </param>
        /// <param name='decrement'>
        /// The decrement at which the event will repeat. 
        /// </param>
        /// <param name='repeatCount'>
        /// How many times the event may be triggered. Specify 0 to have it repeat indefinitely.
        /// </param>
        /// <param name='call'>
        /// The method to be invoked when the event is triggered.  
        /// </param>
        /// <param name='name'>
        /// A name string. Useful for debug purposes.
        /// </param>
        /// <returns>
        /// A trigger id to be used for future API calls to interact with this specific trigger.
        /// </returns>
        public int AddParticleSpeedRepeatByDecrement(uint particleID, float tolerance, float targetValue,
            float decrement, uint repeatCount, UnityAction<ParticleConditionalInfo> call,
            string name)
        {
            // Create a new event trigger item.
            EventTrigger newTrigger = new EventTrigger(EventTriggerType.Speed,
                EventTriggerMode.RepeatByDecrement,
                targetValue,
                decrement,
                repeatCount,
                tolerance,
                null,
                call,
                name,
                GetNextTriggerUid());

            // Add this trigger to the trigger reference dictionary.
            triggerReference.Add(newTrigger.uid, newTrigger);

            AddParticleTrigger(particleID, newTrigger, false);

            return newTrigger.uid;
        }

        /// <summary>
        /// Adds a particle DistanceTo OneShot trigger. 
        /// This will apply only to the specified particle.
        /// </summary>
        /// <param name='particleID'>
        /// The id of the particle to which the event trigger will be added.
        /// </param>
        /// <param name='tolerance'>
        /// A plus/minus range around the target value in which a match with the target value
        /// can occur.  For example, if the target value is 3.0 and the tolerance is 0.2, 
        /// a distance to the target transform in the range 2.8->3.2 will be considered a match 
        /// and will cause the event to be issued.
        /// </param>
        /// <param name='targetValue'>
        /// The value at which the event will be triggered. 
        /// </param>
        /// <param name='targetTransform'>
        /// A reference to a transform which serves as the target for measuring the distance to
        /// the particle.
        /// </param>
        /// <param name='call'>
        /// The method to be invoked when the event is triggered.  
        /// </param>
        /// <param name='name'>
        /// A name string. Useful for debug purposes.
        /// </param>
        /// <returns>
        /// A trigger id to be used for API calls to interact with this specific trigger.
        /// </returns>
        public int AddParticleDistanceToOneShot(uint particleID, float tolerance, float targetValue,
            Transform targetTransform, UnityAction<ParticleConditionalInfo> call, string name)
        {

            // Create a new event trigger item.
            EventTrigger newTrigger = new EventTrigger(EventTriggerType.DistanceTo,
                EventTriggerMode.OneShot,
                targetValue,
                0,
                1,
                tolerance,
                targetTransform,
                call,
                name,
                GetNextTriggerUid());

            // Add this trigger to the trigger reference dictionary.
            triggerReference.Add(newTrigger.uid, newTrigger);

            AddParticleTrigger(particleID, newTrigger, false);

            return newTrigger.uid;
        }

        /// <summary>
        /// Adds a particle DistanceTo Repeat trigger.
        /// This will apply only to the specified particle.
        /// </summary>
        /// <param name='particleID'>
        /// The id of the particle to which the event trigger will be added.
        /// </param>
        /// <param name='tolerance'>
        /// A plus/minus range around the target value in which a match with the target value
        /// can occur.  For example, if the target value is 3.0 and the tolerance is 0.2, 
        /// a distance to the target transform in the range 2.8->3.2 will be considered a match 
        /// and will cause the event to be issued.
        /// </param>
        /// <param name='targetValue'>
        /// The value at which the event will first be triggered. 
        /// </param>
        /// <param name='targetTransform'>
        /// A reference to a transform which serves as the target for measuring the distance to
        /// the particle.
        /// </param>
        /// <param name='repeatCount'>
        /// How many times the event may be triggered. Specify 0 to have it repeat indefinitely.
        /// </param>
        /// <param name='call'>
        /// The method to be invoked when the event is triggered.  
        /// </param>
        /// <param name='name'>
        /// A name string. Useful for debug purposes.
        /// </param>
        /// <returns>
        /// A trigger id to be used for future API calls to interact with this specific trigger.
        /// </returns>
        public int AddParticleDistanceToRepeat(uint particleID, float tolerance, float targetValue,
            Transform targetTransform, uint repeatCount, UnityAction<ParticleConditionalInfo> call,
            string name)
        {

            // Create a new event trigger item.
            EventTrigger newTrigger = new EventTrigger(EventTriggerType.DistanceTo,
                EventTriggerMode.Repeat,
                targetValue,
                0,
                repeatCount,
                tolerance,
                targetTransform,
                call,
                name,
                GetNextTriggerUid());

            // Add this trigger to the trigger reference dictionary.
            triggerReference.Add(newTrigger.uid, newTrigger);

            AddParticleTrigger(particleID, newTrigger, false);

            return newTrigger.uid;
        }

        /// <summary>
        /// Adds a particle DistanceTo RepeatByIncrement trigger.
        /// This will apply only to the specified particle.
        /// </summary>
        /// <param name='particleID'>
        /// The id of the particle to which the event trigger will be added.
        /// </param>
        /// <param name='tolerance'>
        /// A plus/minus range around the target value in which a match with the target value
        /// can occur.  For example, if the target value is 3.0 and the tolerance is 0.2, 
        /// a distance to the target transform in the range 2.8->3.2 will be considered a match
        /// and will cause the event to be issued.
        /// </param>
        /// <param name='targetValue'>
        /// The value at which the event will first be triggered. 
        /// </param>
        /// <param name='targetTransform'>
        /// A reference to a transform which serves as the target for measuring the distance to
        /// the particle.
        /// </param>
        /// <param name='increment'>
        /// The increment at which the event will repeat. 
        /// </param>
        /// <param name='repeatCount'>
        /// How many times the event may be triggered. Specify 0 to have it repeat indefinitely.
        /// </param>
        /// <param name='call'>
        /// The method to be invoked when the event is triggered.  
        /// </param>
        /// <param name='name'>
        /// A name string. Useful for debug purposes.
        /// </param>
        /// <returns>
        /// A trigger id to be used for future API calls to interact with this specific trigger.
        /// </returns>
        public int AddParticleDistanceToRepeatByIncrement(uint particleID, float tolerance, float targetValue,
            Transform targetTransform, float increment, uint repeatCount, UnityAction<ParticleConditionalInfo> call,
            string name)
        {

            // Create a new event trigger item.
            EventTrigger newTrigger = new EventTrigger(EventTriggerType.DistanceTo,
                EventTriggerMode.RepeatByIncrement,
                targetValue,
                increment,
                repeatCount,
                tolerance,
                targetTransform,
                call,
                name,
                GetNextTriggerUid());

            // Add this trigger to the trigger reference dictionary.
            triggerReference.Add(newTrigger.uid, newTrigger);

            AddParticleTrigger(particleID, newTrigger, false);

            return newTrigger.uid;
        }

        /// <summary>
        /// Adds a particle DistanceTo RepeatByDecrement trigger.
        /// This will apply only to the specified particle.
        /// </summary>
        /// <param name='particleID'>
        /// The id of the particle to which the event trigger will be added.
        /// </param>
        /// <param name='tolerance'>
        /// A plus/minus range around the target value in which a match with the target value
        /// can occur.  For example, if the target value is 3.0 and the tolerance is 0.2, 
        /// a distance to the target transform in the range 2.8->3.2 will be considered a match
        ///  and will cause the event to be issued.
        /// </param>
        /// <param name='targetValue'>
        /// The value at which the event will first be triggered. 
        /// </param>
        /// <param name='targetTransform'>
        /// A reference to a transform which serves as the target for measuring the distance to
        /// the particle.
        /// </param>
        /// <param name='decrement'>
        /// The decrement at which the event will repeat. 
        /// </param>
        /// <param name='repeatCount'>
        /// How many times the event may be triggered. Specify 0 to have it repeat indefinitely.
        /// </param>
        /// <param name='call'>
        /// The method to be invoked when the event is triggered.  
        /// </param>
        /// <param name='name'>
        /// A name string. Useful for debug purposes.
        /// </param>
        /// <returns>
        /// A trigger id to be used for future API calls to interact with this specific trigger.
        /// </returns>
        public int AddParticleDistanceToRepeatByDecrement(uint particleID, float tolerance, float targetValue,
            Transform targetTransform, float decrement, uint repeatCount, UnityAction<ParticleConditionalInfo> call,
            string name)
        {

            // Create a new event trigger item.
            EventTrigger newTrigger = new EventTrigger(EventTriggerType.DistanceTo,
                EventTriggerMode.RepeatByDecrement,
                targetValue,
                decrement,
                repeatCount,
                tolerance,
                targetTransform,
                call,
                name,
                GetNextTriggerUid());

            // Add this trigger to the trigger reference dictionary.
            triggerReference.Add(newTrigger.uid, newTrigger);

            AddParticleTrigger(particleID, newTrigger, false);

            return newTrigger.uid;
        }

        /// <summary>
        /// Adds a particle RemainingLifetime OneShot trigger. This will apply only to the specified
        /// particle.
        /// </summary>
        /// <param name='particleID'>
        /// The id of the particle to which the event trigger will be added.
        /// </param>
        /// <param name='tolerance'>
        /// A positive range beyond the target value in which a match with the target value
        /// can occur.  For example, if the target value is 5.0 and the tolerance is 0.1, 
        /// a time lived value in the range 5.0->5.1 will be considered a match and will cause 
        /// the event to be issued.
        /// </param>
        /// <param name='targetValue'>
        /// The value at which the event will be triggered. 
        /// </param>
        /// <param name='call'>
        /// The method to be invoked when the event is triggered.  
        /// </param>
        /// <param name='name'>
        /// A name string. Useful for debug purposes.
        /// </param>
        /// <returns>
        /// A trigger id to be used for API calls to interact with this specific trigger.
        /// </returns>
        public int AddParticleRemainingLifetimeOneShot(uint particleID, float tolerance, float targetValue,
            UnityAction<ParticleConditionalInfo> call, string name)
        {

            // Create a new event trigger item.
            EventTrigger newTrigger = new EventTrigger(EventTriggerType.RemainingLifetime,
                EventTriggerMode.OneShot,
                targetValue,
                0,
                1,
                tolerance,
                null,
                call,
                name,
                GetNextTriggerUid());

            // Add this trigger to the trigger reference dictionary.
            triggerReference.Add(newTrigger.uid, newTrigger);

            AddParticleTrigger(particleID, newTrigger, false);

            return newTrigger.uid;
        }

        /// <summary>
        /// Adds a particle RemainingLifeTime RepeatByDecrement trigger. This will apply only to 
        /// the specified particle.
        /// </summary>
        /// <param name='particleID'>
        /// The id of the particle to which the event trigger will be added.
        /// </param>
        /// <param name='tolerance'>
        /// A positive range beyond the target value in which a match with the target value
        /// can occur.  For example, if the target value is 5.0 and the tolerance is 0.1, 
        /// a time lived value in the range 5.0->5.1 will be considered a match and will cause 
        /// the event to be issued.
        /// </param>
        /// <param name='targetValue'>
        /// The value at which the event will first be triggered. 
        /// </param>
        /// <param name='decrement'>
        /// The time decrement at which the event will repeat. 
        /// </param>
        /// <param name='repeatCount'>
        /// How many times the event may be triggered. Specify 0 to have it repeat indefinitely.
        /// </param>
        /// <param name='call'>
        /// The method to be invoked when the event is triggered.  
        /// </param>
        /// <param name='name'>
        /// A name string. Useful for debug purposes.
        /// </param>
        /// <returns>
        /// A trigger id to be used for API calls to interact with this specific trigger.
        /// </returns>
        public int AddParticleRemainingLifetimeRepeatByDecrement(uint particleID, float tolerance, float targetValue,
            float decrement, uint repeatCount, UnityAction<ParticleConditionalInfo> call,
            string name)
        {

            // Create a new event trigger item.
            EventTrigger newTrigger = new EventTrigger(EventTriggerType.RemainingLifetime,
                EventTriggerMode.RepeatByIncrement,
                targetValue,
                decrement,
                repeatCount,
                tolerance,
                null,
                call,
                name,
                GetNextTriggerUid());

            // Add this trigger to the trigger reference dictionary.
            triggerReference.Add(newTrigger.uid, newTrigger);

            AddParticleTrigger(particleID, newTrigger, false);

            return newTrigger.uid;
        }

        /// <summary>
        /// Adds a particle Frame trigger. This will apply only to 
        /// the specified particle. This event will be dispatched every frame.
        /// There is no mode associated with Frame triggers since they unconditionally 
        /// trigger every frame as long as dispatch is enabled.
        /// </summary>
        /// <param name='particleID'>
        /// The id of the particle to which the event trigger will be added.
        /// </param>
        /// <param name='call'>
        /// The method to be invoked when the event is triggered.  
        /// </param>
        /// <param name='name'>
        /// A name string. Useful for debug purposes.
        /// </param>
        /// <returns>
        /// A trigger id to be used for future API calls to interact with this specific trigger.
        /// </returns>
        public int AddParticleFrame(uint particleID, UnityAction<ParticleConditionalInfo> call,
            string name)
        {

            // Create a new event trigger item.
            EventTrigger newTrigger = new EventTrigger(EventTriggerType.Frame,
                EventTriggerMode.None,
                0,
                0,
                0,
                0,
                null,
                call,
                name,
                GetNextTriggerUid());

            // Add this trigger to the trigger reference dictionary.
            triggerReference.Add(newTrigger.uid, newTrigger);

            AddParticleTrigger(particleID, newTrigger, false);

            return newTrigger.uid;
        }

        /// <summary>
        /// Adds a particle Custom trigger. This will apply only to 
        /// the specified particle. There is no mode associated with
        /// Custom triggers since their behavior is determined by the specified 
        /// custom evaluator.
        /// </summary>
        /// <param name='particleID'>
        /// The id of the particle to which the event trigger will be added.
        /// </param>
        /// <param name='evaluator'>
        /// The object-method to be invoked that evaluates whether or not the event
        /// should be triggered. This method will be called every frame for the 
        /// specified particle with dispatch enabled. Bear this in mind when 
        /// considering the performance aspects of the evaluator method.
        /// 
        /// The evaluator must set the CustomTriggerInfo 'doTrigger' property to true 
        /// to cause the trigger to dispatch the event.
        /// </param>
        /// <param name='call'>
        /// The object-method to be invoked when the event is triggered.  
        /// </param>
        /// <param name='name'>
        /// A name string. Useful for debug purposes.
        /// </param>
        /// <returns>
        /// A trigger id to be used for API calls to interact with this specific trigger.
        /// </returns>
        public int AddParticleCustom(uint particleID, UnityAction<CustomTriggerInfo> evaluator,
            UnityAction<ParticleConditionalInfo> call, string name)
        {

            // Create a new event trigger item.
            EventTrigger newTrigger = new EventTrigger(EventTriggerType.Custom,
                EventTriggerMode.None,
                evaluator,
                call,
                name,
                GetNextTriggerUid());

            // Add this trigger to the trigger reference dictionary.
            triggerReference.Add(newTrigger.uid, newTrigger);

            AddParticleTrigger(particleID, newTrigger, false);

            return newTrigger.uid;
        }

        /// <summary>
        /// Removes a conditional trigger for a specific particle. The trigger to be removed is specified
        /// by its uid. The trigger uid is returned when the trigger is created.
        /// </summary>
        /// <param name='particleID'>
        /// The particleID from which the trigger will be removed.
        /// </param>
        /// </summary>
        /// <param name='uid'>
        /// The uid for the trigger to remove.
        /// </param>
        public void RemoveParticleTrigger(uint particleID, int uid)
        {

            if (particleInfo.ContainsKey(particleID))
            {

                if (particleID != triggerEvalParticleID)
                {

                    RemoveTriggerFromParticle(particleID, uid);

                }
                else
                {
                    // The specified particle's triggers are currently being evaluated.
                    // Queue the requested removal.
                    triggerUidQueue.Add(uid);
                }
            }
        }

        /// <summary>
        /// Returns the number of times an event has been triggered for a specified particle. 
        /// </summary>
        /// <param name='particleID'>
        /// The id of the particle to query.
        /// </param>
        /// <param name='uid'>
        /// The uid for the event trigger to query.
        /// </param>
        /// <returns>
        /// The number of times the specified event has been triggered for the given particle. 
        /// -1 is returned if either the particleID or uid could not be located.
        /// </returns>
        public int GetNumTimesTriggered(uint particleID, int uid)
        {

            int result = -1;

            if (particleInfo.ContainsKey(particleID))
            {

                // Find the trigger in the triggers list of the specified particle.
                EventTriggerState match = particleInfo[particleID].triggerStates.Find(
                    n => (n.triggerDescriptor.uid == uid));

                if (match != null)
                {

                    result = match.numTimesTriggered;

                }
            }
            return result;
        }

        /// @cond INTERNAL
        // Public function intended only for testing purposes.
        public bool TEST_VerifyAllParticlesUid(int targetUid)
        {

            bool passed = true;

            print("TEST_VerifyAllParticlesUid targetUid=" + targetUid);

            // Loop thru all the particleInfo entries and ensure that every 
            // entry in the triggerStates list refers to the specified trigger 
            // uid and no others.
            foreach (uint particleID in particleInfo.Keys)
            {
                workInfoItem = particleInfo[particleID];
                if (workInfoItem.triggerStates.Count == 0)
                {
                    // There should be a reference to the specified uid. 
                    // There are none.
                    Debug.Log("test failed: particleID " + particleID + " has no triggers.");
                    passed = false;
                }
                else
                {
                    foreach (EventTriggerState triggerState in workInfoItem.triggerStates)
                    {
                        if (triggerState.triggerDescriptor.uid != targetUid)
                        {
                            Debug.Log("test failed: particleID " + particleID + " refers to uid "
                                + triggerState.triggerDescriptor.uid + ". Target uid is " + targetUid);
                            passed = false;
                        }
                    }
                }
            }

            return passed;
        }
        /// @endcond

        /* ------------------------------------------------------------------
		   ------------------------------------------------------------------
		   -- Internals --
		   ------------------------------------------------------------------
		   ------------------------------------------------------------------ */

        private class NumericStringComparer : IComparer<string>
        {

            public int Compare(string x, string y)
            {
                if (Int32.Parse(x) < Int32.Parse(y))
                {
                    return -1;
                }
                else if (Int32.Parse(x) > Int32.Parse(y))
                {
                    return 1;
                }
                else
                {
                    return 0;
                }
            }
        }

        // Current particle system components.
        private ParticleSystem partSystem;

        // The current set of particles from the particle system.
        private ParticleSystem.Particle[] particles;
        private int numParticles;

        private List<Vector4> customParticleData = new List<Vector4>();
        private uint nextParticleID = 1;
        private uint particleID;

        // Data representing the current state of a trigger. Stored per particle.
        private class EventTriggerState
        {

            public enum LoopState
            {
                Running,
                Complete
            }

            public EventTrigger triggerDescriptor;

            // Track how many times this event has been triggered.
            public int numTimesTriggered;

            // Used for RepeatBy<x> events.
            // The next value that will cause the event to trigger.
            public float nextTriggerFloat;

            // The delta value used to compute the next trigger value.
            public float deltaFloat;

            // Used for repeat events that are testing for tolerance equality.
            // Rather than possibly triggering in multiple sequential frames,
            // we will wait for the target property to pass outside the tolerance
            // range before we allow it to trigger again.
            public bool waitingForNonEquality;

            // The total stopwatch ticks spent in event handlers for this trigger.
            public double ticksInEventHandlers;

        }

        // Every trigger has a unique id. It's used for finding a specific trigger
        // when using the API to add/remove triggers. The first 256 trigger ids are
        // reserved for use by explicit dispatcher events.
        private int nextTriggerUid = 256;

        // Dispatcher explicit ids.
        private const int frame_start_event_uid = 1;
        private const int frame_end_event_uid = 2;
        private const int birth_event_uid = 128;
        private const int death_event_uid = 129;

        /* ------------------------------------------------------------------
		   -- Trigger Reference Dictionary --

			This dictionary is used to access triggers by their uid.
			
			Specifically, we use this to ensure that all event listeners
			are removed from any Unity events associated with the trigger
			when the event dispatcher is destroyed. 

			Event listeners apparently have a strong reference to the objects
			which they target (i.e. generally Unity game objects). When
			the scene is unloaded we want to make sure that those objects
			can be collected by the garbage collector.
		   ------------------------------------------------------------------ */
        private Dictionary<int, EventTrigger> triggerReference;

        /* ------------------------------------------------------------------
		   -- Game Object Attachment --

			This structure defines an attachment to a particle. The position
			of the attachment will be updated every frame to track the 
			particle, according to the attachment specification.
		   ------------------------------------------------------------------ */
        private enum AttachmentType
        {
            Position,
            Follower
        }
        private struct GOAttachment
        {
            public AttachmentType type;
            public GameObject go;
            public Vector3 offset;
            public float followDistance;
            public bool alignToTravel;
            public Vector3 smoothedVelocity;
            public float smoothing;
        }

        /* ------------------------------------------------------------------
		   -- Particle Info Dictionary --

			This dictionary is used to track particle information for detecting 
			and dispatching particle event messages. Its key is a unique ID 
			assigned to each particle when the particle is born.  That unique 
			ID is stored in the custom data list associated with the particle 
			system. This works because the custom data list is always kept 
			1-to-1 with the system's particle array.
		   ------------------------------------------------------------------ */

        private class ParticleInfoItem
        {

            // Should any events be issued for this particle?
            public bool dispatchEvents = true;

            // This flag is used for detecting particle death events.  When this
            // flag is false immediately after traversing the particles array, it 
            // indicates the corresponding particle has disappeared from the particle
            // array, i.e. died.
            public bool keep = false;

            // We keep this to send along with a death event.  It's updated every
            // frame.
            public ParticleSystem.Particle particle;

            // Length of time this particle has been alive.
            public float timeLived = 0.0f;

            // Distance this particle has traveled.
            public float distanceTraveled = 0.0f;
            public Vector3 prevPosition = Vector3.zero;

            // List of event trigger states. This list maintains the state information 
            // needed to process both global triggers and per particle triggers.
            public List<EventTriggerState> triggerStates;

            // List of game objects attached to this particle. Attached game objects will move with the
            // Particle according to the attachment specification.
            public List<GOAttachment> attachments;

            // The generic/global client data for this particle.
            // This support for storing a single piece of client data was the original implementation.
            // It is maintained for backwards compatibility with the API and because it may yield
            // slightly better performance when generating events (no need for dictionary key existence
            // checks and lookups).
            public ParticleInfoClientData clientData;

            // A dictionary that contains the keyed client data for this particle.
            // The key to the dictionary is a client-specified string that identifies a set of data
            // for a client determined purpose. Using a dictionary here allows multiple client scripts
            // to operate on the particles of the same particle system without those scripts needing 
            // to explicitly merge their client data into a single structure.
            public Dictionary<string, ParticleInfoClientData> clientDataDict;

        }
        private Dictionary<uint, ParticleInfoItem> particleInfo;

        // Event dispatcher state information.
        private int numParticlesLiving;
        private int numParticlesDeceased;
        private int numParticlesDispatchDisabled;

        // A list of particle IDs for particles that died (or were otherwise removed)
        // during the current frame.
        private List<uint> deadParticles;

        private ParticleSystem.Particle workParticle;
        private ParticleInfoItem workInfoItem;
        private EventTriggerState workTriggerState;
        private DispatcherFrameStartInfo workFrameStartInfo = new DispatcherFrameStartInfo();
        private DispatcherFrameEndInfo workFrameEndInfo = new DispatcherFrameEndInfo();
        private ParticleDeathInfo workDeathInfo = new ParticleDeathInfo();
        private ParticleBirthInfo workBirthInfo = new ParticleBirthInfo();
        private ParticleConditionalInfo workConditionalInfo = new ParticleConditionalInfo();
        private CustomTriggerInfo workCustomTriggerInfo = new CustomTriggerInfo();

        System.Diagnostics.Stopwatch eventHandlerTimer;

        // All per particle client data will be initialized to this when the
        // particle is born. The client may change it later.
        // This applies only to the generic client data.
        private ParticleInfoClientData defaultClientData = null;

        // For enabling/disabling particle array update at the end of dispatch for each frame.
        private bool doParticleArrayUpdate = true;

        // When trigger evaluation is active this variable is set to the particleID being evaluated.
        // When trigger evaluation is not active, it will be -1.
        // Used to determine whether or not an added/removed trigger can be processed immediately
        // or must be queued.
        private int triggerEvalParticleID = -1;

        // List of event trigger states. This list serves as a queue for triggers that could 
        // not be added immediately to a particle's triggerStates when the AddParticle* API
        // was called. 
        private List<EventTriggerState> triggerStatesQueue;

        // List of trigger uids. This list serves as a queue for triggers that could 
        // not be removed immediately from a particle's triggerStates when the RemoveParticleTrigger API
        // was called.
        private List<int> triggerUidQueue;

        public ParticleSystem targetPs;
        public int channelDispatcher;
        private void Awake()
        {

            // Get refs to the particle system components.
            partSystem = targetPs != null ? targetPs : this.GetComponent<ParticleSystem>();

            if (partSystem == null)
            {
                Debug.LogError("ParticleEventDispatcher: The ParticleEventDispatcher could not find "
                    + "a particle system.  Place the ParticleEventDispatcher on a game object "
                    + "that contains a Unity ParticleSystem component for which events will be "
                    + "dispatched. Error object: " + this.gameObject.name);

                doDispatch = false;
                return;
            }

            // Allocate a dictionary for looking up triggers by their uid.
            triggerReference = new Dictionary<int, EventTrigger>(1000);

            // Allocate an array for particles.
            particles = new ParticleSystem.Particle[partSystem.main.maxParticles];

            // Allocate a dictionary for tracking info about each particle.
            particleInfo = new Dictionary<uint, ParticleInfoItem>(1000);

            // Allocate a list for keeping track of dead items to remove from
            // the particleInfo dictionary.
            deadParticles = new List<uint>();

            // Initialize UI specified global event triggers.
            EventTrigger trigger;
            for (int i = 0; i < globalTriggers.Count; i++)
            {

                trigger = globalTriggers[i];

                if (trigger.mode == EventTriggerMode.OneShot)
                {
                    // Explicitly set trigger limit to 1 for one shot events.
                    trigger.triggerLimit = 1;
                }
                else if (trigger.repeatCountType == EventTriggerRepeatCount.RepeatInfinite)
                {
                    // Explicitly set trigger limit to 0 for repeat infinite events.
                    trigger.triggerLimit = 0;
                }

                // Assign the unique trigger id for this descriptor.
                trigger.uid = GetNextTriggerUid();

                // This trigger came from the inspector UI so it's a persistent trigger.
                trigger.isPersistent = true;

                // This trigger came from the inspector UI so it's a global trigger.
                trigger.isGlobal = true;

                // Add this trigger to the trigger reference dictionary.
                triggerReference.Add(trigger.uid, trigger);
            }

            // Upgrade dispatcher state.
            numParticlesLiving = 0;
            numParticlesDeceased = 0;
            numParticlesDispatchDisabled = 0;

            // Upgrade the event handler timer.
            eventHandlerTimer = new System.Diagnostics.Stopwatch();

            // Allocate the trigger states queue.
            triggerStatesQueue = new List<EventTriggerState>();

            // Allocate the trigger uid queue.
            triggerUidQueue = new List<int>();
        }

        private void Update()
        {

            if (dispatchTime == DispatchTime.Update)
            {
                DispatchUpdate();
            }
        }

        private void LateUpdate()
        {

            if (dispatchTime == DispatchTime.LateUpdate)
            {
                DispatchUpdate();
            }
        }

        // Detect and dispatch particle events each frame.
        private void DispatchUpdate()
        {

            if (doDispatch)
            {

                // Get all current particles.
                numParticles = partSystem.GetParticles(particles);
                //print("Update: numParticles=" + numParticles);

                // Get all the custom particle data. Custom data is 1-to-1 with the particle array. 
                partSystem.GetCustomParticleData(customParticleData, ParticleSystemCustomData.Custom2);
                /*
                print("After GetCustomParticleData.......................");
                for (int i = 0; i < customParticleData.Count; i++) {
                    print("customParticleData[" + i + "] = " + customParticleData[i]);
                }
                */

                // Issue dispatch frame start event.
                if (dispatchStartEvent != null)
                {
                    workFrameStartInfo.Init(this, partSystem);
                    dispatchStartEvent.Invoke(workFrameStartInfo);
                }

                // Loop thru the particles and determine particles that have undergone
                // events.
                for (int i = 0; i < numParticles; i++)
                {
                    workParticle = particles[i];

                    // Assign a unique ID to a particle without an ID.
                    // A particle without an ID signifies this particle has just been born.
                    if (GetIDByChannel(i) < 1.0f)
                    {
                        SetIDByChannel(i,nextParticleID);
                        // customParticleData[i] = new Vector4(nextParticleID, 0, 0, 0);
                        ProcessNewParticle(i);
                        nextParticleID++;

                    }
                    else
                    {

                        ProcessExistingParticle(i);
                    }
                }

                // Issue dispatch frame end event.
                if (dispatchEndEvent != null)
                {
                    workFrameEndInfo.Init(this, partSystem);
                    dispatchEndEvent.Invoke(workFrameEndInfo);
                }

                // Update particle system custom data with new particle ID info.
                /*
                print("Before SetCustomParticleData.......................");
                for (int i = 0; i < customParticleData.Count; i++) {
                    print("customParticleData[" + i + "] = " + customParticleData[i]);
                }
                */
                partSystem.SetCustomParticleData(customParticleData, ParticleSystemCustomData.Custom2);
                // Update system particles with any changes that event handlers may have made.
                // Note - 15 Dec 2020: This call to SetParticles *must* occur after the call to SetCustomParticleData.
                // If it occurs before, the custom particle data provided by GetCustomParticleData will be incorrect
                // in the case that particles have trails and the trails do not die with the particles. Specifically,
                // when a particle dies, its data will continue to be returned in the custom particle data array and the
                // most recently created, still living, particle's data will disappear from the custom particle data array.
                // This issue occurred in the Frame_SineWaves scene, causing newer waves to jump to the death position of 
                // a wave whose particle just died.
                // To-do: Consider what happens if event handler caused more particles to be 
                // created in this system, e.g. call to Emit().
                if (doParticleArrayUpdate)
                {
                    partSystem.SetParticles(particles, numParticles);
                }
                // Check for dead particles and dispatch death events.
                ProcessDeadParticles();

            }

            if (showDashboard)
            {
                UpdateDashboard();
            }

        }

        private float GetIDByChannel(int particleIndex)
        {
            switch (channelDispatcher)
            {
                case 0: return customParticleData[particleIndex].x;
                case 1: return customParticleData[particleIndex].y;
                case 2: return customParticleData[particleIndex].z;
                case 3: return customParticleData[particleIndex].w;
                default: return customParticleData[particleIndex].x;
            }
        }
        
        private void SetIDByChannel(int particleIndex,float particleID)
        {
            switch (channelDispatcher)
            {
                case 0:  customParticleData[particleIndex]= new Vector4(particleID,0f,0f,0f);
                    break;
                case 1: customParticleData[particleIndex]= new Vector4(0f,particleID,0f,0f);
                    break;
                case 2: customParticleData[particleIndex]= new Vector4(0f,0f,particleID,0f);
                    break;
                case 3: customParticleData[particleIndex]= new Vector4(0f,0f,0f,particleID);
                    break;
                default: customParticleData[particleIndex]= new Vector4(0f,0f,0f,0f);
                    break;
            }
        }

        // Perform init for a particle that was just born.
        private void ProcessNewParticle(int pSysIndex)
        {

            numParticlesLiving++;

            // Upgrade a new entry for the particle info dictionary.
            workInfoItem = new ParticleInfoItem();
            workInfoItem.keep = true;
            workInfoItem.particle = workParticle;
            workInfoItem.timeLived = 0;
            workInfoItem.distanceTraveled = 0;
            workInfoItem.prevPosition = workParticle.position;
            workInfoItem.clientData = defaultClientData;

            // Create the client data dictionary. 
            workInfoItem.clientDataDict = new Dictionary<string, ParticleInfoClientData>();

            // Traverse the global triggers to init the global trigger states list
            // for this particle.
            workInfoItem.triggerStates = new List<EventTriggerState>();
            //print("ProcessNewParticle: # global triggers=" + globalTriggers.Count + " pSysIndex=" + pSysIndex);
            foreach (EventTrigger trigger in globalTriggers)
            {
                //if (nextParticleID == 1) {
                //	print("Upgrade particle triggers: name=" + trigger.name);
                //}

                workTriggerState = CreateTriggerStateFromTrigger(trigger);
                workInfoItem.triggerStates.Add(workTriggerState);
            }

            // Add this new particle to our particle info dictionary.
            if (particleInfo.ContainsKey(nextParticleID))
            {
                uint largestKey = particleInfo.Keys.OrderByDescending(k => k).FirstOrDefault();
                nextParticleID = largestKey + 1;
            }
            particleInfo.Add(nextParticleID, workInfoItem);
            Debug.Log($"ParticleEvent {GetInstanceID()} Process New  {nextParticleID}");

            // Is event dispatch happening for this particle?
            if (workInfoItem.dispatchEvents)
            {

                // Is anyone registered to receive birth events?
                if (birthEvent != null)
                {
                    // This particle was just born. Fill-in event data and dispatch birth event.
                    workBirthInfo.Init(this, partSystem, particles, workInfoItem.particle, pSysIndex,
                        nextParticleID, workInfoItem.clientData);
                    birthEvent.Invoke(workBirthInfo);
                }
            }
        }

        // This method will be invoked once each frame per existing particle.
        // Update the particle info dictionary entry and evaluate trigger conditions.
        private void ProcessExistingParticle(int pSysIndex)
        {



            // Update the particle info dictionary to note that the current
            // particle is still alive and record its current data.
            particleID = (uint)GetIDByChannel(pSysIndex);
                // (uint)customParticleData[pSysIndex].x;
            workInfoItem = particleInfo[particleID];
            workInfoItem.keep = true;
            workInfoItem.particle = workParticle;
            workInfoItem.timeLived += Time.deltaTime;

            //print("ProcessExistingParticle: pSysIndex=" + pSysIndex + " particleID=" + particleID);

            /*
			if (Vector3.Distance(workInfoItem.prevPosition,
				workParticle.position) > equalityTolerance) {
				print("particleID=" + particleID + " travelled > " + equalityTolerance +
					" in one frame.");
			}
			*/
            workInfoItem.distanceTraveled +=
                Vector3.Distance(workInfoItem.prevPosition,
                    workParticle.position);

            workInfoItem.prevPosition = workParticle.position;

            // If particle has attached game objects, update their positions now.
            GOAttachment attachment;
            if (workInfoItem.attachments != null)
            {
                for (int i = 0; i < workInfoItem.attachments.Count; i++)
                {

                    attachment = workInfoItem.attachments[i];

                    // Smooth the followed velocity vector to control the abruptness of angular position changes
                    // to the follower.
                    attachment.smoothedVelocity = Vector3.Lerp(attachment.smoothedVelocity,
                                                               GetTotalVelocity(particleID),
                                                               Time.deltaTime * attachment.smoothing);

                    if (attachment.type == AttachmentType.Follower)
                    {
                        attachment.go.transform.position = GetFollowerPosition(
                            ParticleHelper.ParticlePositionToWorldSpace(partSystem, workParticle.position),
                            attachment.smoothedVelocity, attachment.followDistance);

                        if (attachment.alignToTravel)
                        {
                            attachment.go.transform.localRotation = Quaternion.LookRotation(attachment.smoothedVelocity.normalized,
                                                                                            attachment.go.transform.up);
                        }
                    }
                    else
                    {
                        attachment.go.transform.position =
                            ParticleHelper.ParticlePositionToWorldSpace(partSystem, workParticle.position)
                                      + attachment.offset;

                        if (attachment.alignToTravel)
                        {
                            attachment.go.transform.localRotation = Quaternion.LookRotation(GetTotalVelocity(particleID).normalized,
                                                                                            attachment.go.transform.up);
                        }
                        UpdateSize(attachment,particleID);
                    }

                    workInfoItem.attachments[i] = attachment;
                }
            }

            // If event dispatch has been turned off for this particle,
            // bypass event detection and dispatch.
            if (workInfoItem.dispatchEvents)
            {
                EvaluateTriggerConditions(pSysIndex, particleID, workInfoItem);
            }
        }

        private void EvaluateTriggerConditions(int pSysIndex, uint particleID,
            ParticleInfoItem infoItem)
        {

            //print("EvaluateTriggerConditions called...");

            // Starting trigger evaluation for the specified particle.
            triggerEvalParticleID = (int)particleID;
            foreach (EventTriggerState triggerState in infoItem.triggerStates)
            {

                //if (particleID == 1) {
                //	print("EvaluateTriggerConditions: name=" + triggerState.triggerDescriptor.name);
                //}

                // If trigger limit met, we're done.
                // A triggerLimit of zero means to repeat indefinitely (e.g. Repeat or 
                // RepeatByIncrement).
                // A OneShot will have a triggerLimit of 1.
                if (triggerState.triggerDescriptor.triggerLimit == 0 ||
                    triggerState.numTimesTriggered < triggerState.triggerDescriptor.triggerLimit)
                {

                    // What type of trigger is it?
                    switch (triggerState.triggerDescriptor.type)
                    {
                        case EventTriggerType.TimeLived:
                            EvaluateTimeLivedTrigger(pSysIndex, particleID, infoItem, triggerState);
                            break;

                        case EventTriggerType.DistanceTraveled:
                            EvaluateDistanceTraveledTrigger(pSysIndex, particleID, infoItem, triggerState);
                            break;

                        case EventTriggerType.Size:
                            EvaluateSizeTrigger(pSysIndex, particleID, infoItem, triggerState);
                            break;

                        case EventTriggerType.RemainingLifetime:
                            EvaluateRemainingLifetimeTrigger(pSysIndex, particleID, infoItem, triggerState);
                            break;

                        case EventTriggerType.DistanceTo:
                            EvaluateDistanceToTrigger(pSysIndex, particleID, infoItem, triggerState);
                            break;
                        case EventTriggerType.Frame:
                            EvaluateFrameTrigger(pSysIndex, particleID, infoItem, triggerState);
                            break;
                        case EventTriggerType.Custom:
                            EvaluateCustomTrigger(pSysIndex, particleID, infoItem, triggerState);
                            break;

                        case EventTriggerType.Speed:
                            EvaluateSpeedTrigger(pSysIndex, particleID, infoItem, triggerState);
                            break;
                    }
                }

                // Particle data may have been updated when an event handler was invoked.
                // Update the infoItem particle data from the particles array to ensure that 
                // particle data is not lost in the case that multiple events are dispatched
                // in the same frame.
                infoItem.particle = particles[pSysIndex];

            }
            // Trigger evaluation for the particle is complete.
            triggerEvalParticleID = -1;
            if (triggerStatesQueue.Count > 0)
            {
                // An event handler added one or more triggers for this particle. 
                // Now that we're done traversing the trigger states collection, we can add them.
                infoItem.triggerStates.AddRange(triggerStatesQueue);
                triggerStatesQueue.Clear();
            }
            if (triggerUidQueue.Count > 0)
            {
                // An event handler removed one or more triggers for this particle. 
                // Now that we're done traversing the trigger states collection, we can remove them.
                foreach (int uid in triggerUidQueue)
                {
                    RemoveTriggerFromParticle(particleID, uid);
                }
                triggerUidQueue.Clear();
            }
        }

        private void EvaluateTimeLivedTrigger(int pSysIndex, uint particleID,
            ParticleInfoItem infoItem, EventTriggerState triggerState)
        {

            // Determine if the specified trigger condition is met.

            bool doTrigger = false;
            float tolerance = triggerState.triggerDescriptor.toleranceFloat;
            switch (triggerState.triggerDescriptor.mode)
            {
                case EventTriggerMode.OneShot:
                    if (triggerState.numTimesTriggered == 0)
                    {
                        if (infoItem.timeLived >= triggerState.nextTriggerFloat)
                        {
                            if (infoItem.timeLived < triggerState.nextTriggerFloat + tolerance)
                            {
                                doTrigger = true;
                            }
                        }
                    }
                    break;
                case (EventTriggerMode.RepeatByIncrement):
                    if (infoItem.timeLived >= triggerState.nextTriggerFloat)
                    {
                        if (infoItem.timeLived < triggerState.nextTriggerFloat + tolerance)
                        {
                            //print("EvaluateTimeLivedTrigger called... timeLived=" + infoItem.timeLived + 
                            //	" uid=" + triggerState.triggerDescriptor.uid +
                            //	" triggerLimit=" + triggerState.triggerDescriptor.triggerLimit +
                            //	" numTimesTriggered=" + triggerState.numTimesTriggered);
                            doTrigger = true;
                        }
                    }
                    break;
                default:
                    Debug.LogWarning("WARNING: ParticleEventDispatcher - Event type of TimeLived does not " +
                        "support event mode of " + triggerState.triggerDescriptor.mode.ToString());
                    return;
            }

            // Has the time lived event condition been satisfied?
            if (doTrigger)
            {

                // Is anyone receiving this conditional event?
                if (triggerState.triggerDescriptor.eventHandlers != null)
                {
                    triggerState.numTimesTriggered++;

                    // Calculate the time at which the next event trigger should occur.
                    // Used only for RepeatBy<x> mode events.
                    if (triggerState.triggerDescriptor.mode == EventTriggerMode.RepeatByIncrement)
                    {
                        // Calculate the time at which the next event trigger should occur.
                        // Used only for repeat mode events.
                        // Because frame rate has a discrete resolution, the trigger will always be satisfied
                        // at a time slightly greater than the target. If we simply set distanceNextTime
                        // to the current timeLived + trigger time, we will get an accumulation of 
                        // "errors" in the trigger time.
                        // Example:  TimeLived  RepeatByIncrement  timeLived=3  delta=1
                        //     1st trigger actual time @ 3.02 => nextTrigger = 4.02
                        //     2nd trigger actual time @ 4.05 => nextTrigger = 5.05
                        //     3rd trigger actual time @ 5.07 => nextTrigger = 6.07
                        //     etc.
                        // The calculation below attempts to compensate for cumulative error in such cases and 
                        // ensure that the next trigger time will be a multiple of the requested trigger
                        // time lived.
                        triggerState.nextTriggerFloat = triggerState.triggerDescriptor.timeLived
                            + Mathf.Floor((infoItem.timeLived
                            - triggerState.triggerDescriptor.timeLived + triggerState.deltaFloat)
                            / triggerState.deltaFloat) * triggerState.deltaFloat;
                    }

                    // Upgrade event info and dispatch the event.
                    workConditionalInfo.Init(this, partSystem, particles, infoItem.particle,
                        pSysIndex, particleID, triggerState.triggerDescriptor.uid, infoItem.clientData);
                    eventHandlerTimer.Reset();
                    eventHandlerTimer.Start();
                    triggerState.triggerDescriptor.eventHandlers.Invoke(workConditionalInfo);
                    eventHandlerTimer.Stop();
                    triggerState.ticksInEventHandlers += eventHandlerTimer.ElapsedTicks;
                    //print("elapsed time=" + eventHandlerTimer.ElapsedMilliseconds);
                    //print("elapsed ticks=" + eventHandlerTimer.ElapsedTicks);
                }
            }
        }

        private void EvaluateDistanceTraveledTrigger(int pSysIndex, uint particleID,
            ParticleInfoItem infoItem, EventTriggerState triggerState)
        {

            // Determine if the specified trigger condition is met.

            //print("EvaluateDistanceTraveledTrigger called...");

            bool doTrigger = false;
            float tolerance = triggerState.triggerDescriptor.toleranceFloat;
            switch (triggerState.triggerDescriptor.mode)
            {
                case EventTriggerMode.OneShot:
                    if (triggerState.numTimesTriggered == 0)
                    {
                        if (infoItem.distanceTraveled >= triggerState.nextTriggerFloat)
                        {
                            if (infoItem.distanceTraveled < triggerState.nextTriggerFloat + tolerance)
                            {
                                doTrigger = true;
                            }
                        }
                    }
                    break;
                case EventTriggerMode.RepeatByIncrement:
                    if (infoItem.distanceTraveled >= triggerState.nextTriggerFloat)
                    {
                        if (infoItem.distanceTraveled < triggerState.nextTriggerFloat + tolerance)
                        {
                            doTrigger = true;
                        }
                    }
                    break;
                default:
                    Debug.LogWarning("WARNING: ParticleEventDispatcher - Event type of DistanceTraveled does not " +
                        "support event mode of " + triggerState.triggerDescriptor.mode.ToString());
                    return;
            }

            // Has the event condition been satisfied?
            if (doTrigger)
            {

                // Is anyone receiving this conditional event?
                if (triggerState.triggerDescriptor.eventHandlers != null)
                {
                    triggerState.numTimesTriggered++;
                    if (triggerState.triggerDescriptor.mode == EventTriggerMode.RepeatByIncrement)
                    {
                        // Calculate the distance at which the next event trigger should occur.
                        // Used only for repeat mode events.
                        // Because frame rate has a discrete resolution, the trigger will always be satisfied
                        // at a distance slightly greater than the target. If we simply set distanceNextTrigger
                        // to the current distanceTraveled + trigger distance, we will gt an accumulation of 
                        // "errors" in the trigger distance.
                        // Example:  DistanceTraveled  Repeat  distance=1
                        //     1st trigger actual distance @ 1.02 => distanceNextTrigger = 2.02
                        //     2nd trigger actual distance @ 2.05 => distanceNextTrigger = 3.05
                        //     3rd trigger actual distance @ 3.07 => distanceNextTrigger = 4.07
                        //     etc.
                        // The calculation below attempts to compensate for cumulative error in such cases and 
                        // ensure that the next trigger distance will be a multiple of the requested trigger
                        // distance.
                        // Also, it is possible that the particle speed will cause the particle's distance
                        // traveled in a single frame to exceed the requested trigger distance.  This calculation
                        // will ensure that events trigger as close to the expected intervals as possible in
                        // this case.
                        // The potential drawback to this approach is that consecutive events
                        // may trigger closer than the desired distance when the frame resolution is exceeded.
                        triggerState.nextTriggerFloat = triggerState.triggerDescriptor.distanceTraveled
                            + Mathf.Floor((infoItem.distanceTraveled
                            - triggerState.triggerDescriptor.distanceTraveled + triggerState.deltaFloat)
                            / triggerState.deltaFloat) * triggerState.deltaFloat;
                        //print("distanceTraveled=" + infoItem.distanceTraveled);
                        //print("deltaFloat=" + triggerState.deltaFloat);
                        //print("nextTriggerFloat=" + triggerState.nextTriggerFloat);
                    }

                    // Upgrade event info and dispatch the event.
                    workConditionalInfo.Init(this, partSystem, particles, infoItem.particle,
                        pSysIndex, particleID, triggerState.triggerDescriptor.uid, infoItem.clientData);
                    eventHandlerTimer.Reset();
                    eventHandlerTimer.Start();
                    triggerState.triggerDescriptor.eventHandlers.Invoke(workConditionalInfo);
                    eventHandlerTimer.Stop();
                    triggerState.ticksInEventHandlers += eventHandlerTimer.ElapsedTicks;
                }
            }
        }

        private void EvaluateSizeTrigger(int pSysIndex, uint particleID,
            ParticleInfoItem infoItem, EventTriggerState triggerState)
        {

            // Determine if the specified trigger condition is met.
            bool doTrigger = false;
            bool isToleranceEqual = false;
            float tolerance = triggerState.triggerDescriptor.toleranceFloat;

            // Get current particle size. 
            float currentSize = particles[pSysIndex].GetCurrentSize(partSystem);

            // Determine tolerance equality.
            if (currentSize >= triggerState.nextTriggerFloat - tolerance
                && currentSize <= triggerState.nextTriggerFloat + tolerance)
            {
                isToleranceEqual = true;
            }
            else
            {
                triggerState.waitingForNonEquality = false;
            }

            switch (triggerState.triggerDescriptor.mode)
            {

                case EventTriggerMode.OneShot:
                    if (triggerState.numTimesTriggered == 0)
                    {
                        if (isToleranceEqual)
                        {
                            doTrigger = true;
                        }
                    }
                    break;
                case (EventTriggerMode.Repeat):
                    if (isToleranceEqual && !triggerState.waitingForNonEquality)
                    {
                        triggerState.waitingForNonEquality = true;
                        doTrigger = true;
                    }
                    break;
                case (EventTriggerMode.RepeatByIncrement):
                    if (isToleranceEqual && !triggerState.waitingForNonEquality)
                    {
                        triggerState.waitingForNonEquality = true;
                        doTrigger = true;
                    }
                    break;
                case (EventTriggerMode.RepeatByDecrement):
                    if (isToleranceEqual && !triggerState.waitingForNonEquality)
                    {
                        triggerState.waitingForNonEquality = true;
                        doTrigger = true;
                    }
                    break;
                default:
                    Debug.LogWarning("WARNING: ParticleEventDispatcher - Event type of Size does not " +
                        "support event mode of " + triggerState.triggerDescriptor.mode.ToString());
                    return;
            }

            // Has the size event condition been satisfied?
            if (doTrigger)
            {

                // Is anyone receiving this conditional event?
                if (triggerState.triggerDescriptor.eventHandlers != null)
                {
                    triggerState.numTimesTriggered++;

                    if (triggerState.triggerDescriptor.mode == EventTriggerMode.RepeatByIncrement)
                    {

                        triggerState.nextTriggerFloat = triggerState.triggerDescriptor.size
                            + Mathf.Floor((currentSize + tolerance
                            - triggerState.triggerDescriptor.size + triggerState.deltaFloat)
                            / triggerState.deltaFloat) * triggerState.deltaFloat;

                        //print("currentSize= " + currentSize);
                        //print("deltaFloat= " + triggerState.deltaFloat);
                        //print("nextTriggerFloat= " + triggerState.nextTriggerFloat);

                    }
                    else if (triggerState.triggerDescriptor.mode == EventTriggerMode.RepeatByDecrement)
                    {

                        triggerState.nextTriggerFloat = triggerState.triggerDescriptor.size
                            - Mathf.Floor((triggerState.triggerDescriptor.size
                                - currentSize + tolerance
                                + triggerState.deltaFloat)
                                / triggerState.deltaFloat) * triggerState.deltaFloat;

                        //print("currentSize= " + currentSize);
                        //print("deltaFloat= " + triggerState.deltaFloat);
                        //print("nextTriggerFloat= " + triggerState.nextTriggerFloat);
                    }

                    // Upgrade event info and dispatch the event.
                    workConditionalInfo.Init(this, partSystem, particles, infoItem.particle,
                        pSysIndex, particleID, triggerState.triggerDescriptor.uid, infoItem.clientData);
                    eventHandlerTimer.Reset();
                    eventHandlerTimer.Start();
                    triggerState.triggerDescriptor.eventHandlers.Invoke(workConditionalInfo);
                    eventHandlerTimer.Stop();
                    triggerState.ticksInEventHandlers += eventHandlerTimer.ElapsedTicks;
                }
            }
        }

        private void EvaluateRemainingLifetimeTrigger(int pSysIndex, uint particleID,
            ParticleInfoItem infoItem, EventTriggerState triggerState)
        {

            // Determine if the specified trigger condition is met.

            bool doTrigger = false;
            float tolerance = triggerState.triggerDescriptor.toleranceFloat;
            float remainingLifetime = particles[pSysIndex].remainingLifetime;
            //print("remainingLifetime=" + remainingLifetime);
            switch (triggerState.triggerDescriptor.mode)
            {
                case EventTriggerMode.OneShot:
                    if (triggerState.numTimesTriggered == 0)
                    {
                        if (remainingLifetime <= triggerState.nextTriggerFloat)
                        {
                            if (remainingLifetime > triggerState.nextTriggerFloat - tolerance)
                            {
                                doTrigger = true;
                            }
                        }
                    }
                    break;
                case (EventTriggerMode.RepeatByDecrement):
                    if (remainingLifetime <= triggerState.nextTriggerFloat)
                    {
                        if (remainingLifetime > triggerState.nextTriggerFloat - tolerance)
                        {
                            doTrigger = true;
                        }
                    }
                    break;
                default:
                    Debug.LogWarning("WARNING: ParticleEventDispatcher - Event type of RemainingLifetime does not " +
                        "support event mode of " + triggerState.triggerDescriptor.mode.ToString());
                    return;
            }

            // Has the remaining lifetime event condition been satisfied?
            if (doTrigger)
            {

                // Is anyone receiving this conditional event?
                if (triggerState.triggerDescriptor.eventHandlers != null)
                {
                    triggerState.numTimesTriggered++;

                    // Calculate the time at which the next event trigger should occur.
                    // Used only for RepeatBy<x> mode events.
                    if (triggerState.triggerDescriptor.mode == EventTriggerMode.RepeatByDecrement)
                    {
                        // Calculate the time at which the next event trigger should occur.
                        // Used only for repeat mode events.
                        // Because frame rate has a discrete resolution, the trigger will always be satisfied
                        // at a time slightly different than the target. If we simply set nextTriggerFloat
                        // to the current remaining lifetime - decrement time, we will get an accumulation of 
                        // "errors" in the trigger time.
                        // Example:  RemainingLifetime  RepeatByDecrement  remainingLifetime=5  decrement=1
                        //     1st trigger actual remaining lifetime @ 4.97 => nextTrigger = 3.97
                        //     2nd trigger actual time @ 3.95 => nextTrigger = 2.95
                        //     3rd trigger actual time @ 2.90 => nextTrigger = 1.90
                        //     etc.
                        // The calculation below attempts to compensate for cumulative error in such cases and 
                        // ensure that the next trigger time will be a multiple of the requested decrement.
                        triggerState.nextTriggerFloat = triggerState.triggerDescriptor.remainingLifetime
                            - Mathf.Floor((triggerState.triggerDescriptor.remainingLifetime
                                - remainingLifetime + tolerance
                                + triggerState.deltaFloat)
                                / triggerState.deltaFloat) * triggerState.deltaFloat;
                    }

                    // Upgrade event info and dispatch the event.
                    workConditionalInfo.Init(this, partSystem, particles, infoItem.particle,
                        pSysIndex, particleID, triggerState.triggerDescriptor.uid, infoItem.clientData);
                    eventHandlerTimer.Reset();
                    eventHandlerTimer.Start();
                    triggerState.triggerDescriptor.eventHandlers.Invoke(workConditionalInfo);
                    eventHandlerTimer.Stop();
                    triggerState.ticksInEventHandlers += eventHandlerTimer.ElapsedTicks;
                }
            }
        }

        private void EvaluateDistanceToTrigger(int pSysIndex, uint particleID,
            ParticleInfoItem infoItem, EventTriggerState triggerState)
        {

            // Determine if the specified trigger condition is met.
            bool doTrigger = false;
            bool isToleranceEqual = false;
            float tolerance = triggerState.triggerDescriptor.toleranceFloat;

            // Get distance to the target position. 
            float currentDistanceTo;
            currentDistanceTo = Vector3.Distance(
                ParticleHelper.ParticlePositionToWorldSpace(partSystem, particles[pSysIndex].position),
                triggerState.triggerDescriptor.distanceToTarget.position);

            // Determine tolerance equality.
            if (currentDistanceTo >= triggerState.nextTriggerFloat - tolerance
                && currentDistanceTo <= triggerState.nextTriggerFloat + tolerance)
            {
                isToleranceEqual = true;
            }
            else
            {
                triggerState.waitingForNonEquality = false;
            }

            switch (triggerState.triggerDescriptor.mode)
            {

                case EventTriggerMode.OneShot:
                    if (triggerState.numTimesTriggered == 0)
                    {
                        if (isToleranceEqual)
                        {
                            doTrigger = true;
                        }
                    }
                    break;
                case (EventTriggerMode.Repeat):
                    if (isToleranceEqual && !triggerState.waitingForNonEquality)
                    {
                        triggerState.waitingForNonEquality = true;
                        doTrigger = true;
                    }
                    break;
                case (EventTriggerMode.RepeatByIncrement):
                    if (isToleranceEqual && !triggerState.waitingForNonEquality)
                    {
                        triggerState.waitingForNonEquality = true;
                        doTrigger = true;
                    }
                    break;
                case (EventTriggerMode.RepeatByDecrement):
                    if (isToleranceEqual && !triggerState.waitingForNonEquality)
                    {
                        triggerState.waitingForNonEquality = true;
                        doTrigger = true;
                    }
                    break;
                default:
                    Debug.LogWarning("WARNING: ParticleEventDispatcher - Event type of DistanceTo does not " +
                        "support event mode of " + triggerState.triggerDescriptor.mode.ToString());
                    return;
            }

            // Has the distanceTo event condition been satisfied?
            if (doTrigger)
            {

                // Is anyone receiving this conditional event?
                if (triggerState.triggerDescriptor.eventHandlers != null)
                {
                    triggerState.numTimesTriggered++;

                    if (triggerState.triggerDescriptor.mode == EventTriggerMode.RepeatByIncrement)
                    {

                        triggerState.nextTriggerFloat = triggerState.triggerDescriptor.size
                            + Mathf.Floor((currentDistanceTo + tolerance
                                - triggerState.triggerDescriptor.size + triggerState.deltaFloat)
                                / triggerState.deltaFloat) * triggerState.deltaFloat;

                        //print("currentSize= " + currentSize);
                        //print("deltaFloat= " + triggerState.deltaFloat);
                        //print("nextTriggerFloat= " + triggerState.nextTriggerFloat);

                    }
                    else if (triggerState.triggerDescriptor.mode == EventTriggerMode.RepeatByDecrement)
                    {

                        triggerState.nextTriggerFloat = triggerState.triggerDescriptor.size
                            - Mathf.Floor((triggerState.triggerDescriptor.size
                                - currentDistanceTo + tolerance
                                + triggerState.deltaFloat)
                                / triggerState.deltaFloat) * triggerState.deltaFloat;

                        //print("currentSize= " + currentSize);
                        //print("deltaFloat= " + triggerState.deltaFloat);
                        //print("nextTriggerFloat= " + triggerState.nextTriggerFloat);
                    }

                    // Upgrade event info and dispatch the event.
                    workConditionalInfo.Init(this, partSystem, particles, infoItem.particle,
                        pSysIndex, particleID, triggerState.triggerDescriptor.uid, infoItem.clientData);
                    eventHandlerTimer.Reset();
                    eventHandlerTimer.Start();
                    triggerState.triggerDescriptor.eventHandlers.Invoke(workConditionalInfo);
                    eventHandlerTimer.Stop();
                    triggerState.ticksInEventHandlers += eventHandlerTimer.ElapsedTicks;
                }
            }
        }

        private void EvaluateFrameTrigger(int pSysIndex, uint particleID,
            ParticleInfoItem infoItem, EventTriggerState triggerState)
        {

            // Determine if the specified trigger condition is met.
            // If a frame trigger is present, we always activate it.
            bool doTrigger = true;

            if (doTrigger)
            {

                // Is anyone receiving this conditional event?
                if (triggerState.triggerDescriptor.eventHandlers != null)
                {
                    triggerState.numTimesTriggered++;

                    // Upgrade event info and dispatch the event.
                    workConditionalInfo.Init(this, partSystem, particles, infoItem.particle,
                        pSysIndex, particleID, triggerState.triggerDescriptor.uid, infoItem.clientData);
                    eventHandlerTimer.Reset();
                    eventHandlerTimer.Start();
                    triggerState.triggerDescriptor.eventHandlers.Invoke(workConditionalInfo);
                    eventHandlerTimer.Stop();
                    triggerState.ticksInEventHandlers += eventHandlerTimer.ElapsedTicks;
                    //print("elapsed time=" + eventHandlerTimer.ElapsedMilliseconds);
                    //print("elapsed ticks=" + eventHandlerTimer.ElapsedTicks);
                }
            }
        }

        private void EvaluateCustomTrigger(int pSysIndex, uint particleID,
            ParticleInfoItem infoItem, EventTriggerState triggerState)
        {

            // Has the custom evaluator been set?
            if (triggerState.triggerDescriptor.customEvaluator != null)
            {

                // Upgrade custom trigger info and invoke the custom trigger evaluator.
                workCustomTriggerInfo.Init(this, partSystem, particles, infoItem.particle,
                    pSysIndex, particleID, triggerState.triggerDescriptor.uid, infoItem.clientData,
                    false);
                //eventHandlerTimer.Reset();
                //eventHandlerTimer.Start();
                triggerState.triggerDescriptor.customEvaluator.Invoke(workCustomTriggerInfo);
                //eventHandlerTimer.Stop();
                //triggerState.ticksInEventHandlers += eventHandlerTimer.ElapsedTicks;

                // Determine if the specified trigger condition is met.
                // Our custom evaluator will set the doTrigger variable.
                if (workCustomTriggerInfo.doTrigger)
                {

                    // Is anyone receiving this conditional event?
                    if (triggerState.triggerDescriptor.eventHandlers != null)
                    {
                        triggerState.numTimesTriggered++;

                        // Upgrade event info and dispatch the event.
                        workConditionalInfo.Init(this, partSystem, particles, infoItem.particle,
                            pSysIndex, particleID, triggerState.triggerDescriptor.uid, infoItem.clientData);
                        eventHandlerTimer.Reset();
                        eventHandlerTimer.Start();
                        triggerState.triggerDescriptor.eventHandlers.Invoke(workConditionalInfo);
                        eventHandlerTimer.Stop();
                        triggerState.ticksInEventHandlers += eventHandlerTimer.ElapsedTicks;
                        //print("elapsed time=" + eventHandlerTimer.ElapsedMilliseconds);
                        //print("elapsed ticks=" + eventHandlerTimer.ElapsedTicks);
                    }
                }
            }
        }

        private void EvaluateSpeedTrigger(int pSysIndex, uint particleID,
            ParticleInfoItem infoItem, EventTriggerState triggerState)
        {

            // Determine if the specified trigger condition is met.
            bool doTrigger = false;
            bool isToleranceEqual = false;
            float tolerance = triggerState.triggerDescriptor.toleranceFloat;

            // Get current particle speed. 
            Vector3 totalVelocity = GetParticleTotalVelocity(particleID);
            float currentSpeed = totalVelocity.magnitude;

            // Determine tolerance equality.
            if (currentSpeed >= triggerState.nextTriggerFloat - tolerance
                && currentSpeed <= triggerState.nextTriggerFloat + tolerance)
            {
                isToleranceEqual = true;
            }
            else
            {
                triggerState.waitingForNonEquality = false;
            }

            switch (triggerState.triggerDescriptor.mode)
            {

                case EventTriggerMode.OneShot:
                    if (triggerState.numTimesTriggered == 0)
                    {
                        if (isToleranceEqual)
                        {
                            doTrigger = true;
                        }
                    }
                    break;
                case (EventTriggerMode.Repeat):
                    if (isToleranceEqual && !triggerState.waitingForNonEquality)
                    {
                        triggerState.waitingForNonEquality = true;
                        doTrigger = true;
                    }
                    break;
                case (EventTriggerMode.RepeatByIncrement):
                    if (isToleranceEqual && !triggerState.waitingForNonEquality)
                    {
                        triggerState.waitingForNonEquality = true;
                        doTrigger = true;
                    }
                    break;
                case (EventTriggerMode.RepeatByDecrement):
                    if (isToleranceEqual && !triggerState.waitingForNonEquality)
                    {
                        triggerState.waitingForNonEquality = true;
                        doTrigger = true;
                    }
                    break;
                default:
                    Debug.LogWarning("WARNING: ParticleEventDispatcher - Event type of Speed does not " +
                        "support event mode of " + triggerState.triggerDescriptor.mode.ToString());
                    return;
            }

            // Has the speed event condition been satisfied?
            if (doTrigger)
            {

                //print("currentSpeed= " + currentSpeed);
                //print("deltaFloat= " + triggerState.deltaFloat);
                //print("nextTriggerFloat= " + triggerState.nextTriggerFloat);

                // Is anyone receiving this conditional event?
                if (triggerState.triggerDescriptor.eventHandlers != null)
                {
                    triggerState.numTimesTriggered++;

                    if (triggerState.triggerDescriptor.mode == EventTriggerMode.RepeatByIncrement)
                    {

                        triggerState.nextTriggerFloat = triggerState.triggerDescriptor.speed
                            + Mathf.Floor((currentSpeed + tolerance
                            - triggerState.triggerDescriptor.speed + triggerState.deltaFloat)
                            / triggerState.deltaFloat) * triggerState.deltaFloat;

                    }
                    else if (triggerState.triggerDescriptor.mode == EventTriggerMode.RepeatByDecrement)
                    {

                        triggerState.nextTriggerFloat = triggerState.triggerDescriptor.speed
                            - Mathf.Floor((triggerState.triggerDescriptor.speed
                                - currentSpeed + tolerance + triggerState.deltaFloat)
                                / triggerState.deltaFloat) * triggerState.deltaFloat;
                    }

                    // Upgrade event info and dispatch the event.
                    workConditionalInfo.Init(this, partSystem, particles, infoItem.particle,
                        pSysIndex, particleID, triggerState.triggerDescriptor.uid, infoItem.clientData);
                    eventHandlerTimer.Reset();
                    eventHandlerTimer.Start();
                    triggerState.triggerDescriptor.eventHandlers.Invoke(workConditionalInfo);
                    eventHandlerTimer.Stop();
                    triggerState.ticksInEventHandlers += eventHandlerTimer.ElapsedTicks;
                }
            }
        }

        private void ProcessDeadParticles()
        {

            // Loop thru the particleInfo dictionary and process any dead particles.
            deadParticles.Clear();

            foreach (uint particleID in particleInfo.Keys)
            {
                workInfoItem = particleInfo[particleID];

                if (workInfoItem.keep == false)
                {
                    // This particle has died. 
                    //print("ProcessDeadParticles: " + this.name + " particle " + particleID + " has died.");

                    // Are we dispatching events for this particle?
                    if (workInfoItem.dispatchEvents)
                    {

                        // Anyone listening?
                        if (deathEvent != null)
                        {

                            // Fill-in event data and dispatch death event.
                            workDeathInfo.Init(this, partSystem, particleID, workInfoItem.particle,
                                workInfoItem.clientData);
                            deathEvent.Invoke(workDeathInfo);
                        }
                    }

                    // Record for removal from dictionary (can't remove while iterating it).
                    deadParticles.Add(particleID);
                }
                else
                {
                    // Reset this flag for the next event detection pass.
                    workInfoItem.keep = false;
                }
            }

            // Remove the dead particles from the dictionary.
            foreach (uint particleID in deadParticles)
            {

                ClearParticleInfo(particleID);
            }
        }

        // Clear all particle dispatch information for a single particle.
        private void ClearParticleInfo(uint particleID)
        {

            workInfoItem = particleInfo[particleID];

            if (workInfoItem.dispatchEvents == false)
            {
                // This particle no longer living. Remove it from dispatch counts.
                numParticlesDispatchDisabled--;
            }

            // Remove all particle triggers.
            RemoveAllTriggersFromParticle(particleID);

            //workInfoItem.clientData = null;

            // Remove any keyed client data.
            workInfoItem.clientDataDict.Clear();
            
            Debug.Log($"ParticleEvent {GetInstanceID()} Process Remove  {nextParticleID}");
            // Remove from the particle dictionary. RIP.
            particleInfo.Remove(particleID);
            numParticlesLiving--;
            numParticlesDeceased++;

        }

        // Clears all particle dispatch info for the dispatcher.
        // NOTE: This only clears the particle info dictionary, it does not clear the custom particle
        // data that is stored with the particle system.
        private void ClearAllParticleInfo()
        {

            deadParticles.Clear();

            foreach (uint particleID in particleInfo.Keys)
            {

                // Record id for removal from particleInfo dictionary (can't remove while iterating it).
                deadParticles.Add(particleID);

            }

            // Remove the particles from the dictionary.
            foreach (uint particleID in deadParticles)
            {

                ClearParticleInfo(particleID);
            }
        }

        // Clear all custom particle data that is stored with the particle system.
        private void ClearAllCustomData()
        {

            // Get all current particles.
            numParticles = partSystem.GetParticles(particles);

            // Get all the custom particle data. Custom data is 1-to-1 with the particle array. 
            partSystem.GetCustomParticleData(customParticleData, ParticleSystemCustomData.Custom2);

            for (int i = 0; i < customParticleData.Count; i++)
            {
                customParticleData[i] = Vector4.zero;
            }

            partSystem.SetCustomParticleData(customParticleData, ParticleSystemCustomData.Custom2);
        }

        private void AddGlobalTrigger(EventTrigger trigger, bool addToExisting)
        {

            trigger.isGlobal = true;

            // Add the new trigger descriptor to the list of global triggers.
            globalTriggers.Add(trigger);

            // Now we add this trigger to existing particles.
            if (addToExisting && particleInfo.Count > 0)
            {
                AddGlobalTriggerToExistingParticles(trigger);
            }

        }

        private void AddParticleTrigger(uint particleID, EventTrigger trigger, bool isGlobal)
        {

            // If the particleID is valid.
            if (particleInfo.ContainsKey(particleID))
            {

                EventTriggerState newTriggerState;

                // Update the trigger global flag.
                trigger.isGlobal = isGlobal;

                // Create a new trigger state item.
                newTriggerState = CreateTriggerStateFromTrigger(trigger);

                // If the add is for the particle whose triggers are currently being evaluated,
                // we have to queue the trigger until the current evaluation pass is complete. 
                // This is to prevent adding an item to a collection that is being iterated,
                // which will cause an exception.
                if (triggerEvalParticleID != particleID)
                {
                    // Add it immediately to the triggers for the specified particle.
                    particleInfo[particleID].triggerStates.Add(newTriggerState);
                }
                else
                {
                    // Queue it.
                    triggerStatesQueue.Add(newTriggerState);
                }
            }

        }

        private EventTriggerState CreateTriggerStateFromTrigger(EventTrigger trigger)
        {

            EventTriggerState triggerState = new EventTriggerState();
            triggerState.triggerDescriptor = trigger;
            triggerState.numTimesTriggered = 0;
            switch (trigger.type)
            {
                case EventTriggerType.TimeLived:
                    triggerState.nextTriggerFloat = trigger.timeLived;
                    break;
                case EventTriggerType.DistanceTraveled:
                    triggerState.nextTriggerFloat = trigger.distanceTraveled;
                    break;
                case EventTriggerType.Size:
                    triggerState.nextTriggerFloat = trigger.size;
                    break;
                case EventTriggerType.RemainingLifetime:
                    triggerState.nextTriggerFloat = trigger.remainingLifetime;
                    break;
                case EventTriggerType.DistanceTo:
                    triggerState.nextTriggerFloat = trigger.distanceTo;
                    break;
                case EventTriggerType.Frame:
                    break;
                case EventTriggerType.Speed:
                    triggerState.nextTriggerFloat = trigger.speed;
                    break;
            }
            if (trigger.mode == EventTriggerMode.RepeatByIncrement)
            {
                triggerState.deltaFloat = trigger.increment;
            }
            else if (trigger.mode == EventTriggerMode.RepeatByDecrement)
            {
                triggerState.deltaFloat = trigger.decrement;
            }
            else
            {
                triggerState.deltaFloat = 0;
            }
            triggerState.waitingForNonEquality = false;

            return triggerState;
        }

        private int GetNextTriggerUid()
        {

            nextTriggerUid++;
            return nextTriggerUid;
        }

        // Given a newly added global trigger, traverse the particleInfo dictionary
        // and add the new trigger to the trigger state list for each particle. 
        private void AddGlobalTriggerToExistingParticles(EventTrigger newTrigger)
        {

            foreach (uint particleID in particleInfo.Keys)
            {

                AddParticleTrigger(particleID, newTrigger, true);

                //print("AddGlobalTriggerToExistingParticles: add trigger to particleID " + particleID
                //	+ " added trigger uid " + newTrigger.uid);
            }
        }

        // Given an existing global trigger, traverse the particleInfo dictionary
        // and remove the trigger from any particles that have it.
        private void RemoveGlobalTriggerFromExistingParticles(int uid)
        {

            foreach (uint particleID in particleInfo.Keys)
            {

                RemoveParticleTrigger(particleID, uid);
            }
        }

        // Remove the specified trigger from the specified particle.
        private void RemoveTriggerFromParticle(uint particleID, int uid)
        {

            EventTriggerState match;

            match = particleInfo[particleID].triggerStates.Find(n => (n.triggerDescriptor.uid == uid));

            if (match != null)
            {

                //print("RemoveTriggerFromParticle: " + this.name + " - removing trigger '" + match.triggerDescriptor.name +
                //	"' for particleID " + particleID + "  uid " + uid);

                // For particle-only triggers we know that this is the only reference to the trigger.
                if (!match.triggerDescriptor.isGlobal)
                {
                    // Remove the trigger's event listeners.
                    if (match.triggerDescriptor.eventHandlers != null)
                    {
                        match.triggerDescriptor.eventHandlers.RemoveAllListeners();
                    }
                    if (match.triggerDescriptor.customEvaluator != null)
                    {
                        match.triggerDescriptor.customEvaluator.RemoveAllListeners();
                    }

                    // Remove this trigger from the trigger reference dictionary.
                    triggerReference.Remove(uid);

                    //print("RemoveTriggerFromParticle: " + this.name + " - removed event listeners and trigger reference entry for particleID " 
                    //	+ particleID + "  uid " + uid);
                }

                // Remove from the particle's trigger state list.
                particleInfo[particleID].triggerStates.Remove(match);

            }
        }

        // Remove all triggers from the specified particle.
        private void RemoveAllTriggersFromParticle(uint particleID)
        {

            //print("RemoveAllTriggersFromParticle: " + this.name + " - removing all triggers for particleID " + particleID);

            workInfoItem = particleInfo[particleID];

            foreach (EventTriggerState triggerState in workInfoItem.triggerStates)
            {

                // For particle-only triggers we know that this is the only reference to the trigger.
                if (!triggerState.triggerDescriptor.isGlobal)
                {
                    // Remove the trigger's event listeners.
                    if (triggerState.triggerDescriptor.eventHandlers != null)
                    {
                        triggerState.triggerDescriptor.eventHandlers.RemoveAllListeners();
                    }
                    if (triggerState.triggerDescriptor.customEvaluator != null)
                    {
                        triggerState.triggerDescriptor.customEvaluator.RemoveAllListeners();
                    }

                    // Remove this trigger from the trigger reference dictionary.
                    triggerReference.Remove(triggerState.triggerDescriptor.uid);

                    //print("RemoveAllTriggersFromParticle:  " + this.name + " - removed event listeners and trigger reference entry for trigger '" + triggerState.triggerDescriptor.name +
                    //	"'  uid " + triggerState.triggerDescriptor.uid);
                }
            }

            // Clear the trigger states list. This particle no longer has any triggers.
            particleInfo[particleID].triggerStates.Clear();

        }

        private Vector3 GetParticleTotalVelocity(uint particleID)
        {
            Vector3 totalVelocity;
#if UNITY_2017_3_OR_NEWER
            // totalVelocity, which is the sum of the physics + animated velocities, is only
            // available as a public property starting in 2017.3.
            totalVelocity = particleInfo[particleID].particle.totalVelocity;
#else
			// Prior to 2017.3 we use reflection to get the total velocity. 
			// https://answers.unity.com/questions/1403524/how-does-particlevelocity-relate-to-the-particles.html
			var prop = particleInfo[particleID].particle.GetType().GetField("m_AnimatedVelocity",
						   System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
			Vector3 animatedVelocity = (Vector3)prop.GetValue(particleInfo[particleID].particle);
			totalVelocity = particleInfo[particleID].particle.velocity + animatedVelocity;
#endif
            return totalVelocity;
        }

        
        private float GetParticleSize(uint particleID)
        {
            float size;
#if UNITY_2017_3_OR_NEWER
            // totalVelocity, which is the sum of the physics + animated velocities, is only
            // available as a public property starting in 2017.3.
            size = particleInfo[particleID].particle.GetCurrentSize(partSystem);
#endif
            return size;
        }
        private Vector3 GetFollowerPosition(Vector3 followedPosition, Vector3 followedVelocity, float distance)
        {
            return (-Vector3.Normalize(followedVelocity) * distance + followedPosition);
        }

        // Remove all the event listeners that have been added by API calls.
        // Event listeners that were added in the inspector are not affected.
        private void RemoveAllNonPersistentEventListeners()
        {

            // Remove all non-persistent birth/death/etc. event listners.
            birthEvent.RemoveAllListeners();
            deathEvent.RemoveAllListeners();
            dispatchStartEvent.RemoveAllListeners();
            dispatchEndEvent.RemoveAllListeners();

            // We need to make sure any conditional non-persistent event listeners we added are removed.
            // The trigger reference dictionary contains a reference to every trigger we created,
            // even if that trigger has been removed or was associated with a dead particle.
            // Loop thru the trigger reference dictionary and remove all event listeners for
            // non-persistent triggers.
            EventTrigger trigger;
            foreach (int uid in triggerReference.Keys)
            {

                trigger = triggerReference[uid];
                if (!trigger.isPersistent)
                {
                    if (trigger.eventHandlers != null)
                    {
                        trigger.eventHandlers.RemoveAllListeners();
                        trigger.eventHandlers = null;
                    }
                    if (trigger.customEvaluator != null)
                    {
                        trigger.customEvaluator.RemoveAllListeners();
                        trigger.customEvaluator = null;
                    }
                    //print("ParticleEventDispatcher - RemoveAllNonPersistentEventListeners: " + this.name + " - removed event listeners for " + trigger.name
                    //	+ "  uid " + uid + "  isGlobal=" + trigger.isGlobal);
                }
            }
        }

        // The event dispatcher is going away. Clean-up our mess.
        private void OnDestroy()
        {

            //print("ParticleEventDispatcher - OnDestroy: called for " + this.name);
            RemoveAllNonPersistentEventListeners();

        }


        
        private void OnDisable()
        {
            //Debug.Log("ParticleEventDispatcher - OnDisable: called for " + this.name);

            if (cleanupOnDisable)
            {

                // At the end of this cleanup, the dispatcher will be reset to a "pristine" state,
                // as though the particle system was newly instantiated or the scene had just been loaded.

                //Debug.Log("ParticleEventDispatcher - OnDisable: calling RemoveAllNonPersistentEventListeners...");
                // Removes all non-persistent triggers.
                RemoveAllNonPersistentEventListeners();

                // Clear all the particle data we've been tracking for the particles.
                ClearAllParticleInfo();

                // Reset all the custom data stored with the particle system.
                // To the dispatcher this makes it appear that there are no living particles.
                ClearAllCustomData();
            }
        }

        private void OnEnable()
        {

            //Debug.Log("ParticleEventDispatcher - OnEnable: called for " + this.name);

        }

    }
}
