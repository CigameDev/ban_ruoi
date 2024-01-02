Overview
---------

Participle is a Unity asset that makes it easy to script creative and novel behaviors
for particle effects. At its core, Participle is a flexible event dispatcher that 
offers convenient access to the state of individual particles within Unity's Shuriken
particle system. It makes it simple to construct effects that respond to fundamental
events, such as particle birth and death, as well as more sophisticated conditions
like the length of time a particle has lived or the distance it has traveled.

Participle offers a custom inspector that makes setting up basic and conditional
trigger events straightforward. It also offers a full featured programming API.


Getting Started
---------------

To get started with Participle, look at the example scenes included with the package
in Participle/Examples/Scenes and view the included documentation by clicking the 
"View Participle Documentation" button at the top of the inspector for the 
ParticleEventDispatcher component.

You can also access the documentation here:

https://cogentwhir.com/uploads/participle/documentation_v1_2/html/index.html

Or see the file Participle/Documentation/README_DOCS.txt for details on downloading
and viewing the documentation locally.


Support
-------

Support requests can be directed to:  support@cogentwhir.com

Another resource is the Participle thread on the Unity forums.

https://forum.unity.com/threads/released-participle-particle-event-dispatcher.515960/


Version History
---------------

Version 1.2

    - Add option to perform particle event dispatch during either Update (default) or LateUpdate.
	  The default is set to be Update to ensure backwards compatibility of effects with this version
	  of Participle.  Generally speaking, however, more accurate position information for any objects
	  that may be interacting with particles can be obtained by selecting LateUpdate.  When creating new
	  effects it is recommended to select LateUpdate.

	- Add new methods SetClientDataByKey() and GetClientDataByKey() for storing and 
	  retrieving client data by key. Storing client data by key allows multiple scripts
	  to store, read and modify only the data that is of interest to that script,
	  without the need to be aware that other scripts may also be modifying client data
	  for the same particle.

	- Add Clean Up On Disable option. Enabling the option will cause all non-persistent event listeners
	  (i.e. those added by using the API) to be removed when the particle system is disabled. This is
	  useful when you need to enable and disable a particle system object during a scene. If a particle
	  system object is always enabled or you haven't added Participle event triggers using the runtime
	  API, you don't need to set this.
	  
	- Add new Spirograph example that explicitly emits particles at their proper starting locations to
	  prevent "trail spikes".  An issue with using birth events and then moving particles to a desired 
	  starting position is that, if trails are enabled for the particle system, you will get a trail segment
	  drawn from the emission position to the desired starting position. Since there is no way to 
	  enable/disable trail generation for individual particles, the only way to avoid these trails
	  spikes is to make sure that the particles are emitted at their desired starting position.

	- Fix issue that was causing bizarre behavior in the Frame_SineWaves example. Needed to reorder
	  calls to SetParticles() and SetCustomParticleData() in the particle event dispatcher. 
	  This issue has been reported to Unity and is under investigation as a possible Unity bug.
	  In the meantime, reordering the aforementioned calls seems to fix it.

	- Fix the event info "particle" structure not being up to date when multiple events were being
	  dispatched for the same particle in the same frame. 

	- Fix issue in EH_FollowParticles to prevent null references in the Follow method. If follower
	  particles are emitted independently of the InitFollower method (e.g. Emission module is active),
	  there were previously null ref exceptions in the Follow method. This wasn't a problem with the 
	  example scene associated with this script, but a user encountered it when they
	  adapted the example script for a different purpose.




Version 1.1

    - Add particleID to the data passed on a particle death event - DeathEventInfo.
      Useful if the client has utilized the particleID for constructing/indexing their own
      data structures.  Note that this particleID is only valid for the duration of the
      event callback, as the particle in question has died and its tracked data in the 
      event dispatcher is about to be removed.

    - Add support for attaching game objects to particles via script.
      One or more game objects can be attached to a particle and track the position of 
      the particle either by a position with offset or by following at a specified distance. 
      Attached game objects can be retrieved at any time and also removed.
      The Example scenes Attached_To_Follow, Attached_To_Position and Attached_Space_Bugs 
      demonstrate the use of this feature.

    - Add support for triggering events by particle Speed. This trigger will use the total
      velocity of a particle to calculate its speed, including both the physics velocity and
      animated velocity (e.g. Velocity Over Lifetime) components.
      The Example scene Speed_Bounce demonstrates the use of this feature.
      Also includes the convenience method GetTotalVelocity() that enables fetching the total 
      velocity of a particle (physics + animated) for pre-2017.3 versions of Unity. 


Version 1.0 

    - Initial release.

