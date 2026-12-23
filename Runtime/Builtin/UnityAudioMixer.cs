// SPDX-License-Identifier: Apache-2.0
// © 2024-2026 Depra <n.melnikov@depra.org>

using System.Collections.Generic;
using UnityEngine.Audio;

namespace Depra.Sound.Unity.Builtin
{
	/// <summary>
	/// Maps channels to mixer groups. Controls <see cref="UnityAudioSource"/>s whose output is exactly one of the groups:
	/// child groups must be listed explicitly, and plain AudioSources are not affected.
	/// </summary>
	public sealed class UnityAudioMixer : RoutedAudioMixer<AudioMixerGroup>
	{
		public UnityAudioMixer(IReadOnlyDictionary<AudioChannelId, AudioMixerGroup[]> channels) : base(channels) { }

		protected override void SetRoutePaused(AudioMixerGroup route, bool paused) =>
			UnityAudioRegistry.SetPaused(route, paused);

		protected override void StopRoute(AudioMixerGroup route) => UnityAudioRegistry.Stop(route);
	}
}
