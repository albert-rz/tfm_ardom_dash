namespace UnluckSoftware
{
	// Please ignore the MinMaxCurve error, it is harmless.
	// Gizmos must be enabled for this object.
	using UnityEngine;
	using UnityEditor;

	public class EnableSelectedGameObject :MonoBehaviour
	{
		[HideInInspector]
		public Transform prevSelect;
		[HideInInspector]
		public Transform prevSelectWrong;
		[Header("! Gizmos must be enabled.")]
		public int particleSystems;
		public bool disableMe;
		public string ignoreTag = "  ";
		public bool onlyParticles = true;
		public bool disableOnPlay = true;

		public void Start()
		{
			if (disableOnPlay) gameObject.SetActive(false);
		}

		public void PlayParticles()
		{
			if (!prevSelect) return;
			ParticleSystem pss;
			pss = prevSelect.GetComponent<ParticleSystem>();
			if (!pss) return;
			if (pss.isStopped)
			{
				pss.Clear();
				pss.Play();
			}
		}

#if UNITY_EDITOR
		private void OnDrawGizmos()
		{
			if (disableMe) return;
			if (Selection.activeTransform == null) return;
			PlayParticles();
			Transform s = Selection.activeTransform;
			if (s == prevSelect) return;
			if (s == null) return;
			if (s == prevSelect) return;
			if (s == prevSelectWrong) return;
			if (s.parent == null) return;
			if (s.name.Contains(ignoreTag)) return;

			if (onlyParticles)
			{
				if (!s.GetComponent<ParticleSystem>()) return;
				if (s.parent.GetComponent<ParticleSystem>())
				{
					prevSelectWrong = s;
					return;
				}
			}

			if (prevSelect != null)
			{
				prevSelect.gameObject.SetActive(false);
				s.gameObject.SetActive(true);
				ParticleSystem pss = s.GetComponent<ParticleSystem>();
				if (pss)
				{
					pss.time -= pss.time;
					pss.Stop();
				}
			}
			prevSelect = s;
			CountParticles();
		}
#endif

		void CountParticles()
		{
			ParticleSystem[] obj = (ParticleSystem[])Resources.FindObjectsOfTypeAll(typeof(ParticleSystem));
			particleSystems = 0;
			for (int i = 0; i < obj.Length; i++)
			{
				if (obj[i].transform.parent != null)
				{
					ParticleSystem p = obj[i].transform.parent.GetComponent<ParticleSystem>();
					if (p == null)
					{
						particleSystems++;
					}
				}
			}
		}
	}
}
