// SPDX-License-Identifier: Apache-2.0
// © 2024-2026 Depra <n.melnikov@depra.org>

using System;

namespace Depra.Sound
{
	public sealed class AudioChannelDuplicated : Exception
	{
		public AudioChannelDuplicated(AudioChannelId channel) :
			base($"Audio channel '{channel}' is listed more than once") { }
	}
}
