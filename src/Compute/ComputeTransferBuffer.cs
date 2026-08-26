/* 
 * ComputeTransferBuffer
 * =====================================================================
 * FileName: ComputeTransferBuffer.cs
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
	public sealed class ComputeTransferBuffer : IDisposable
	{
		private ComputeDevice device;
		private IntPtr handle;
		private uint sizeInBytes;
		private ComputeTransferBufferUsage usage;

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
		public ComputeTransferBufferUsage Usage
		{
			get {
				return usage;
			}
		}

		internal ComputeTransferBuffer( ComputeDevice device, uint sizeInBytes, ComputeTransferBufferUsage usage ) {
			if ( device == null ) {
				throw new ArgumentNullException( "device" );
			}

			if ( sizeInBytes == 0 ) {
				throw new ArgumentOutOfRangeException( "sizeInBytes" );
			}

			device.ThrowIfDisposed( );

			this.device = device;
			this.sizeInBytes = sizeInBytes;
			this.usage = usage;

			SDL.SDL_GPUTransferBufferCreateInfo createInfo = new SDL.SDL_GPUTransferBufferCreateInfo( );

			createInfo.usage = ConvertUsage( usage );
			createInfo.size = sizeInBytes;
			createInfo.props = 0;

			handle = SDL.SDL_CreateGPUTransferBuffer( device.Handle, ref createInfo );

			if ( handle == IntPtr.Zero ) {
				throw new InvalidOperationException( "Failed to create GPU transfer buffer: " + SDL.SDL_GetError( ) );
			}
		}

		private static SDL.SDL_GPUTransferBufferUsage ConvertUsage( ComputeTransferBufferUsage usage ) {
			if ( usage == ComputeTransferBufferUsage.Upload ) {
				return SDL.SDL_GPUTransferBufferUsage.SDL_GPU_TRANSFERBUFFERUSAGE_UPLOAD;
			}

			return SDL.SDL_GPUTransferBufferUsage.SDL_GPU_TRANSFERBUFFERUSAGE_DOWNLOAD;
		}

		//
		// Map
		//
		public IntPtr Map( ) {
			if ( handle == IntPtr.Zero ) {
				throw new ObjectDisposedException( "ComputeTransferBuffer" );
			}

			IntPtr result = SDL.SDL_MapGPUTransferBuffer( device.Handle, handle, false );

			if ( result == IntPtr.Zero ) {
				throw new InvalidOperationException( "Failed to map GPU transfer buffer: " + SDL.SDL_GetError( ) );
			}

			return result;
		}
		//
		// Unmap
		//
		public void Unmap( ) {
			if ( handle == IntPtr.Zero ) {
				throw new ObjectDisposedException( "ComputeTransferBuffer" );
			}

			SDL.SDL_UnmapGPUTransferBuffer( device.Handle, handle );
		}

		public void Dispose( ) {
			if ( handle != IntPtr.Zero ) {
				SDL.SDL_ReleaseGPUTransferBuffer( device.Handle, handle );
				handle = IntPtr.Zero;
			}

			device = null;
		}
	}

	public enum ComputeTransferBufferUsage
	{
		Upload,
		Download
	}
}
