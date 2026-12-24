// SPDX-License-Identifier: Apache-2.0
// © 2024-2025 Depra <n.melnikov@depra.org>

using System;
using System.Collections;
using UnityEngine;
using static Depra.Sound.Module;

namespace Depra.Sound
{
	[AddComponentMenu(MENU_PATH + nameof(OneTimeAudioSource), DEFAULT_ORDER)]
	public sealed class OneTimeAudioSource : MonoBehaviour, IAudioSource
	{
		[SerializeField] private SceneAudioSource _target;
		[SerializeField] private float _threshold = 0.1f;

		private IAudioSource _source;
		private Coroutine _selfDestroyCoroutine;

		event Action IAudioSource.Started
		{
			add => _source.Started += value;
			remove => _source.Started -= value;
		}

		event Action<AudioStopReason> IAudioSource.Stopped
		{
			add => _source.Stopped += value;
			remove => _source.Stopped -= value;
		}

		private void Awake() => _source = _target.GetComponent<IAudioSource>();

		private void OnDestroy() => TryStopSelfDestroy();

		bool IAudioSource.IsPlaying => _source.IsPlaying;
		IAudioClip IAudioSource.Current => _source.Current;

		public void Play(IAudioClip clip)
		{
			TryStopSelfDestroy();
			_source.Play(clip);
			_selfDestroyCoroutine = StartCoroutine(SelfDestroy());
		}

		public void Play(IAudioClip clip, ReadOnlySpan<AudioParam> parameters)
		{
			TryStopSelfDestroy();
			_source.Play(clip, parameters);
			_selfDestroyCoroutine = StartCoroutine(SelfDestroy());
		}

		public void Stop() => _source.Stop();

		private IEnumerator SelfDestroy()
		{
			while (_source.IsPlaying)
			{
				yield return null;
			}

			yield return new WaitForSeconds(_threshold);

			_source.Stop();
			Destroy(this);
		}

		private void TryStopSelfDestroy()
		{
			if (_selfDestroyCoroutine != null)
			{
				StopCoroutine(_selfDestroyCoroutine);
			}
		}
	}
}