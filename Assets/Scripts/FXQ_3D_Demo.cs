using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class FXQ_3D_Demo : MonoBehaviour
{
	[Serializable]
	public class LightAndSky
	{
		public string m_Name;

		public Light m_Light;

		public Material m_Skybox;

		public Color m_FogColor;

		public Color m_AmbientLight;
	}

	public FXQ_ParticleType[] m_ParticleTypeList;

	private int m_ParticleType;

	private int m_ParticleTypeOld = -1;

	private int m_ParticleTypeChildCount;

	private int m_ParticleIndex;

	private int m_ParticleIndexOld = -1;

	private ParticleSystem m_Particle;

	private ParticleSystem m_ParticleOld;

	private string m_ParticleTypeName = string.Empty;

	private string m_ParticleName = string.Empty;

	public Canvas m_3DDemo_UI;

	public Button m_SelectDemo_Button;

	public GameObject m_SelectDemo_Window;

	public GameObject m_Options_Window;

	public Toggle m_Options_Toggle_Day;

	public Toggle m_Options_Toggle_Night;

	public Button m_Help_Button;

	public GameObject m_Help_Window;

	public GameObject m_ParticleSelection_Window;

	public Text m_ParticleDetails_Text_Order;

	public Button m_ParticleDetails_Button_ParticleName;

	public Text m_ParticleDetails_Text_Name;

	public GameObject m_HowTo;

	public LightAndSky m_Day;

	public LightAndSky m_Night;

	private void Awake()
	{
		if (base.enabled)
		{
			GUIAnimSystemFREE.Instance.m_GUISpeed = 4f;
			GUIAnimSystemFREE.Instance.m_AutoAnimation = false;
		}
	}

	private void Start()
	{
		if (m_ParticleTypeList.Length > 0)
		{
			m_ParticleType = 0;
			m_ParticleTypeOld = -1;
			m_ParticleIndex = 0;
			m_ParticleIndexOld = -1;
		}
		StartCoroutine(ShowUIs());
	}

	private void Update()
	{
		if (UnityEngine.Input.GetKeyUp(KeyCode.UpArrow))
		{
			NextParticleType();
		}
		else if (UnityEngine.Input.GetKeyUp(KeyCode.DownArrow))
		{
			PreviousParticleType();
		}
		else if (UnityEngine.Input.GetKeyUp(KeyCode.LeftArrow))
		{
			PreviousParticle();
		}
		else if (UnityEngine.Input.GetKeyUp(KeyCode.RightArrow))
		{
			NextParticle();
		}
		else if (UnityEngine.Input.GetKeyUp(KeyCode.Return) || UnityEngine.Input.GetKeyUp(KeyCode.KeypadEnter))
		{
			ShowParticle();
		}
	}

	private IEnumerator ShowUIs()
	{
		GUIAnimSystemFREE.Instance.SetGraphicRaycasterEnable(m_3DDemo_UI, Enable: false);
		yield return new WaitForSeconds(0.25f);
		GUIAnimSystemFREE.Instance.MoveIn(m_Options_Window.transform, EffectsOnChildren: true);
		yield return new WaitForSeconds(0.25f);
		GUIAnimSystemFREE.Instance.MoveIn(m_ParticleDetails_Button_ParticleName.transform, EffectsOnChildren: true);
		yield return new WaitForSeconds(0.5f);
		GUIAnimSystemFREE.Instance.MoveIn(m_ParticleSelection_Window.transform, EffectsOnChildren: true);
		GUIAnimSystemFREE.Instance.MoveIn(m_HowTo.transform, EffectsOnChildren: true);
		yield return new WaitForSeconds(0.25f);
		GUIAnimSystemFREE.Instance.MoveIn(m_SelectDemo_Button.transform, EffectsOnChildren: true);
		GUIAnimSystemFREE.Instance.MoveIn(m_Help_Button.transform, EffectsOnChildren: true);
		GUIAnimSystemFREE.Instance.SetGraphicRaycasterEnable(m_3DDemo_UI, Enable: true);
		ShowParticle();
		SetParticleType(0);
		UpdateToggleDayNight();
	}

	private void ShowParticle()
	{
		if (m_ParticleType >= m_ParticleTypeList.Length)
		{
			m_ParticleType = 0;
		}
		else if (m_ParticleType < 0)
		{
			m_ParticleType = m_ParticleTypeList.Length - 1;
		}
		int num = 0;
		if (m_ParticleType != m_ParticleTypeOld)
		{
			if (m_ParticleTypeOld >= 0)
			{
				num = 0;
				IEnumerator enumerator = m_ParticleTypeList[m_ParticleTypeOld].m_Particles.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						Transform transform = (Transform)enumerator.Current;
						ParticleSystem component = transform.gameObject.GetComponent<ParticleSystem>();
						if (component != null)
						{
							component.Stop();
							component.gameObject.SetActive(value: false);
						}
						num++;
					}
				}
				finally
				{
					IDisposable disposable;
					if ((disposable = (enumerator as IDisposable)) != null)
					{
						disposable.Dispose();
					}
				}
			}
			if (m_ParticleType >= 0)
			{
				num = 0;
				IEnumerator enumerator2 = m_ParticleTypeList[m_ParticleType].m_Particles.GetEnumerator();
				try
				{
					while (enumerator2.MoveNext())
					{
						Transform transform2 = (Transform)enumerator2.Current;
						ParticleSystem component2 = transform2.gameObject.GetComponent<ParticleSystem>();
						if (component2 != null)
						{
							component2.Stop();
							component2.gameObject.SetActive(value: false);
						}
						num++;
					}
				}
				finally
				{
					IDisposable disposable2;
					if ((disposable2 = (enumerator2 as IDisposable)) != null)
					{
						disposable2.Dispose();
					}
				}
			}
			if (m_ParticleTypeOld >= 0)
			{
				m_ParticleTypeList[m_ParticleTypeOld].m_Particles.gameObject.SetActive(value: false);
			}
			if (m_ParticleType >= 0)
			{
				m_ParticleTypeList[m_ParticleType].m_Particles.gameObject.SetActive(value: true);
			}
			m_ParticleTypeName = m_ParticleTypeList[m_ParticleType].m_Particles.name;
			m_ParticleTypeChildCount = m_ParticleTypeList[m_ParticleType].m_Particles.childCount;
		}
		if (m_ParticleIndex >= m_ParticleTypeChildCount)
		{
			m_ParticleIndex = 0;
		}
		else if (m_ParticleIndex < 0)
		{
			m_ParticleIndex = m_ParticleTypeChildCount - 1;
		}
		if (m_ParticleIndex != m_ParticleIndexOld || m_ParticleType != m_ParticleTypeOld)
		{
			if (m_Particle != null)
			{
				m_Particle.Stop();
				m_Particle.gameObject.SetActive(value: false);
			}
			num = 0;
			IEnumerator enumerator3 = m_ParticleTypeList[m_ParticleType].m_Particles.GetEnumerator();
			try
			{
				while (enumerator3.MoveNext())
				{
					Transform transform3 = (Transform)enumerator3.Current;
					if (num == m_ParticleIndex)
					{
						m_ParticleOld = m_Particle;
						m_Particle = transform3.gameObject.GetComponent<ParticleSystem>();
						if (m_Particle != null)
						{
							m_Particle.gameObject.SetActive(value: true);
							m_Particle.Play();
							m_ParticleName = m_Particle.name;
							m_ParticleDetails_Text_Name.text = m_ParticleName;
							m_ParticleDetails_Text_Order.text = m_ParticleTypeName + " (" + (m_ParticleIndex + 1) + " / " + m_ParticleTypeChildCount + ")";
						}
						break;
					}
					num++;
				}
			}
			finally
			{
				IDisposable disposable3;
				if ((disposable3 = (enumerator3 as IDisposable)) != null)
				{
					disposable3.Dispose();
				}
			}
		}
	}

	private void SetParticleType(int ParticleType)
	{
		m_ParticleTypeOld = m_ParticleType;
		m_ParticleType = ParticleType;
		m_ParticleIndexOld = m_ParticleIndex;
		m_ParticleIndex = 0;
		UpdateButtonParticleType();
		ShowParticle();
	}

	private void NextParticleType()
	{
		m_ParticleTypeOld = m_ParticleType;
		m_ParticleType++;
		m_ParticleIndexOld = m_ParticleIndex;
		m_ParticleIndex = 0;
		if (m_ParticleType >= m_ParticleTypeList.Length)
		{
			m_ParticleType = 0;
		}
		UpdateButtonParticleType();
		ShowParticle();
	}

	private void PreviousParticleType()
	{
		m_ParticleTypeOld = m_ParticleType;
		m_ParticleType--;
		m_ParticleIndexOld = m_ParticleIndex;
		m_ParticleIndex = 0;
		if (m_ParticleType < 0)
		{
			m_ParticleType = m_ParticleTypeList.Length - 1;
		}
		UpdateButtonParticleType();
		ShowParticle();
	}

	private void NextParticle()
	{
		m_ParticleIndexOld = m_ParticleIndex;
		m_ParticleIndex++;
		ShowParticle();
	}

	private void PreviousParticle()
	{
		m_ParticleIndexOld = m_ParticleIndex;
		m_ParticleIndex--;
		ShowParticle();
	}

	private void UpdateButtonParticleType()
	{
		for (int i = 0; i < m_ParticleTypeList.Length; i++)
		{
			if (i == m_ParticleType)
			{
				if (m_ParticleTypeList[i].m_Buttons.interactable)
				{
					m_ParticleTypeList[i].m_Buttons.interactable = false;
					GUIAnimFREE component = m_ParticleTypeList[i].m_Buttons.gameObject.GetComponent<GUIAnimFREE>();
					if (component != null)
					{
						component.m_ScaleOut.Enable = true;
						component.m_ScaleOut.Time = 1.5f;
						component.m_ScaleOut.ScaleEnd = new Vector3(1.25f, 1.25f, 1.25f);
						component.MoveOut();
					}
				}
			}
			else if (!m_ParticleTypeList[i].m_Buttons.interactable)
			{
				m_ParticleTypeList[i].m_Buttons.interactable = true;
				GUIAnimFREE component2 = m_ParticleTypeList[i].m_Buttons.gameObject.GetComponent<GUIAnimFREE>();
				if (component2 != null)
				{
					component2.m_ScaleIn.Enable = true;
					component2.m_ScaleIn.Time = 1.5f;
					component2.m_ScaleIn.ScaleBegin = new Vector3(1.25f, 1.25f, 1.25f);
					component2.MoveIn();
				}
			}
		}
	}

	private void UpdateToggleDayNight()
	{
		if (m_Options_Toggle_Day.isOn)
		{
			RenderSettings.skybox = m_Day.m_Skybox;
			RenderSettings.ambientLight = m_Day.m_AmbientLight;
			RenderSettings.fogColor = m_Day.m_FogColor;
			RenderSettings.fog = true;
		}
		else if (m_Options_Toggle_Night.isOn)
		{
			RenderSettings.skybox = m_Night.m_Skybox;
			RenderSettings.ambientLight = m_Night.m_AmbientLight;
			RenderSettings.fogColor = m_Night.m_FogColor;
			RenderSettings.fog = true;
		}
	}

	public void Button_SelectDemo()
	{
		GUIAnimSystemFREE.Instance.MoveOut(m_SelectDemo_Button.transform, EffectsOnChildren: true);
		GUIAnimSystemFREE.Instance.MoveIn(m_SelectDemo_Window.transform, EffectsOnChildren: true);
		FXQ_SoundController.Instance.Play_SoundBack();
	}

	public void Button_SelectDemo_Minimize()
	{
		GUIAnimSystemFREE.Instance.MoveIn(m_SelectDemo_Button.transform, EffectsOnChildren: true);
		GUIAnimSystemFREE.Instance.MoveOut(m_SelectDemo_Window.transform, EffectsOnChildren: true);
		FXQ_SoundController.Instance.Play_SoundBack();
	}

	public void Button_SelectDemo_2D()
	{
		GUIAnimSystemFREE.Instance.LoadLevel("2D Demo", 1f);
		FXQ_SoundController.Instance.Play_SoundPress();
	}

	public void Button_SelectDemo_3D()
	{
	}

	public void Toggle_ShowDay()
	{
		if (m_Options_Toggle_Day.isOn)
		{
			RenderSettings.skybox = m_Day.m_Skybox;
			RenderSettings.ambientLight = m_Day.m_AmbientLight;
			RenderSettings.fogColor = m_Day.m_FogColor;
			RenderSettings.fog = true;
		}
		FXQ_SoundController.Instance.Play_SoundClick();
	}

	public void Toggle_ShowNight()
	{
		if (m_Options_Toggle_Night.isOn)
		{
			RenderSettings.skybox = m_Night.m_Skybox;
			RenderSettings.ambientLight = m_Night.m_AmbientLight;
			RenderSettings.fogColor = m_Night.m_FogColor;
			RenderSettings.fog = true;
		}
		FXQ_SoundController.Instance.Play_SoundClick();
	}

	public void Button_Help()
	{
		GUIAnimSystemFREE.Instance.MoveOut(m_Help_Button.transform, EffectsOnChildren: true);
		GUIAnimSystemFREE.Instance.MoveIn(m_Help_Window.transform, EffectsOnChildren: true);
		FXQ_SoundController.Instance.Play_SoundBack();
	}

	public void Button_Help_Minimize()
	{
		GUIAnimSystemFREE.Instance.MoveIn(m_Help_Button.transform, EffectsOnChildren: true);
		GUIAnimSystemFREE.Instance.MoveOut(m_Help_Window.transform, EffectsOnChildren: true);
		FXQ_SoundController.Instance.Play_SoundBack();
	}

	public void Button_Help_Support()
	{
		Application.OpenURL("mailto:geteamdev@gmail.com");
		FXQ_SoundController.Instance.Play_SoundClick();
	}

	public void Button_Help_Tutorials()
	{
		Application.ExternalEval("window.open('https://www.youtube.com/watch?v=TWpKPCGYEyI','FX Quest 0.4.0')");
		FXQ_SoundController.Instance.Play_SoundClick();
	}

	public void Button_Help_Products()
	{
		Application.ExternalEval("window.open('http://ge-team.com/pages/unity-3d/','GOLD EXPERIENCE TEAM')");
		FXQ_SoundController.Instance.Play_SoundClick();
	}

	public void Button_PlayParticle()
	{
		ShowParticle();
		FXQ_SoundController.Instance.Play_SoundClick();
	}

	public void Button_PreviousParticle()
	{
		PreviousParticle();
		FXQ_SoundController.Instance.Play_SoundClick();
	}

	public void Button_NextParticle()
	{
		NextParticle();
		FXQ_SoundController.Instance.Play_SoundClick();
	}

	public void Button_ParticleType_Abilities()
	{
		SetParticleType(0);
		FXQ_SoundController.Instance.Play_SoundClick();
	}

	public void Button_ParticleType_Explosion()
	{
		SetParticleType(1);
		FXQ_SoundController.Instance.Play_SoundClick();
	}

	public void Button_ParticleType_Fight()
	{
		SetParticleType(2);
		FXQ_SoundController.Instance.Play_SoundClick();
	}

	public void Button_ParticleType_Magic()
	{
		SetParticleType(3);
		FXQ_SoundController.Instance.Play_SoundClick();
	}

	public void Button_ParticleType_Misc()
	{
		SetParticleType(4);
		FXQ_SoundController.Instance.Play_SoundClick();
	}

	public void Button_ParticleType_Prop()
	{
		SetParticleType(5);
		FXQ_SoundController.Instance.Play_SoundClick();
	}
}
