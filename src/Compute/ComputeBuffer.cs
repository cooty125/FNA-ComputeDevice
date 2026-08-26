/* 
 * ComputeBuffer
 * =====================================================================
 * FileName: ComputeBuffer.cs
 * Project: FNA
 * Location: FNA/src/Compute
 * Version: 0.0.0.1
 * ---------------------------------------------------------------------
 * This document is distributed under General Public License v3.0
 * Copyright © David Kutnar 2026 - All rights reserved.
 * =====================================================================
 * Description: 
 * This class serves as an FNA component that enables users
 * to use SDL_GPUDevice for compute operations only
 * =====================================================================
 */

using System;
using SDL3;

namespace Microsoft.Xna.Framework.Compute
{
	public sealed class ComputeBuffer : IDisposable
	{
		private ComputeDevice device;
		private IntPtr handle;
		private uint sizeInBytes;
		private ComputeBufferUsage usage;

		internal IntPtr Handle
		{
			get {
				return handle;
			}
		}

		public uint SizeInBytes
		{
			get {
				return sizeInBytes;
			}
		}
		public ComputeBufferUsage Usage
		{
			get {
				return usage;
			}
		}


		internal ComputeBuffer( ComputeDevice device, uint sizeInBytes, ComputeBufferUsage usage ) {
			if ( device == null ) {
				throw new ArgumentNullException( "device" );
			}

			if ( sizeInBytes == 0 ) {
				throw new ArgumentOutOfRangeException( "sizeInBytes" );
			}

			this.device = device;
			this.sizeInBytes = sizeInBytes;
			this.usage = usage;

			SDL.SDL_GPUBufferCreateInfo createInfo = new SDL.SDL_GPUBufferCreateInfo( );

			createInfo.usage = ConvertUsage( usage );
			createInfo.size = sizeInBytes;
			createInfo.props = 0;

			handle = SDL.SDL_CreateGPUBuffer( device.Handle, ref createInfo );

			if ( handle == IntPtr.Zero ) {
				throw new InvalidOperationException( "Failed to create compute buffer: " + SDL.SDL_GetError( ) );
			}
		}

		private static SDL.SDL_GPUBufferUsageFlags ConvertUsage( ComputeBufferUsage usage ) {
			SDL.SDL_GPUBufferUsageFlags result = 0;

			if ( (usage & ComputeBufferUsage.Read) != 0 ) {
				result |= SDL.SDL_GPUBufferUsageFlags.SDL_GPU_BUFFERUSAGE_COMPUTE_STORAGE_READ;
			}

			if ( (usage & ComputeBufferUsage.Write) != 0 ) {
				result |= SDL.SDL_GPUBufferUsageFlags.SDL_GPU_BUFFERUSAGE_COMPUTE_STORAGE_WRITE;
			}

			return result;
		}

		public void Dispose( ) {
			if ( handle != IntPtr.Zero ) {
				SDL.SDL_ReleaseGPUBuffer( device.Handle, handle );
				handle = IntPtr.Zero;
			}

			device = null;
		}
	}

	[Flags]
	public enum ComputeBufferUsage
	{
		None = 0,
		Read = 1,
		Write = 2,
		ReadWrite = Read | Write
	}
}
