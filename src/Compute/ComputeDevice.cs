/* 
 * ComputeDevice
 * =====================================================================
 * FileName: ComputeDevice.cs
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

#region Using Directives

using System;
using SDL3;
using Microsoft.Xna.Framework.Graphics;

#endregion

namespace Microsoft.Xna.Framework.Compute
{
	public sealed class ComputeDevice : IDisposable
	{
		internal IntPtr Handle { get; private set; }

		public string DriverName { get; private set; }

		public bool IsDisposed {
			get {
				return Handle == IntPtr.Zero;
			}
		}


		public ComputeDevice( ) {
			Handle = SDL3.SDL.SDL_CreateGPUDevice(
				SDL3.SDL.SDL_GPUShaderFormat.SDL_GPU_SHADERFORMAT_SPIRV |
				SDL3.SDL.SDL_GPUShaderFormat.SDL_GPU_SHADERFORMAT_DXIL |
				SDL3.SDL.SDL_GPUShaderFormat.SDL_GPU_SHADERFORMAT_MSL,
				false,
				null
			);

			if ( Handle == IntPtr.Zero ) {
				throw new InvalidOperationException( "SDL_CreateGPUDevice failed: " + SDL3.SDL.SDL_GetError( ) );
			}

			DriverName = SDL3.SDL.SDL_GetGPUDeviceDriver( Handle );
		}

		//
		// CreateComputePipeline
		//
		public ComputePipeline CreateComputePipeline( byte[ ] shaderCode, ComputeShaderFormat format, string entryPoint, uint readOnlyStorageBuffers, uint readWriteStorageBuffers, uint uniformBuffers, uint threadCountX, uint threadCountY, uint threadCountZ ) {
			ThrowIfDisposed( );

			return new ComputePipeline(
				this,
				shaderCode,
				format,
				entryPoint,
				readOnlyStorageBuffers,
				readWriteStorageBuffers,
				uniformBuffers,
				threadCountX,
				threadCountY,
				threadCountZ
			);
		}

		//
		// CreateBuffer
		//
		public ComputeBuffer CreateBuffer( uint sizeInBytes, ComputeBufferUsage usage ) {
			ThrowIfDisposed( );

			return new ComputeBuffer( this, sizeInBytes, usage );
		}
		//
		// CreateTransferBuffer
		//
		public ComputeTransferBuffer CreateTransferBuffer( uint sizeInBytes, ComputeTransferBufferUsage usage ) {
			ThrowIfDisposed( );

			return new ComputeTransferBuffer( this, sizeInBytes, usage );
		}
		//
		// CreateCommandBuffer
		//
		public ComputeCommandBuffer CreateCommandBuffer( ) {
			ThrowIfDisposed( );

			return new ComputeCommandBuffer( this );
		}

		//
		// WaitForIdle
		//
		public void WaitForIdle( ) {
			ThrowIfDisposed( );

			if ( !SDL.SDL_WaitForGPUIdle( Handle ) ) {
				throw new InvalidOperationException( "Failed waiting for GPU idle: " + SDL.SDL_GetError( ) );
			}
		}


		internal void ThrowIfDisposed( )
		{
			if ( Handle == IntPtr.Zero ) {
				throw new ObjectDisposedException( "ComputeDevice" );
			}
		}

		public void Dispose( )
		{
			if ( Handle == IntPtr.Zero ) {
				return;
			}

			SDL3.SDL.SDL_DestroyGPUDevice( Handle );
			Handle = IntPtr.Zero;
		}
	}
}
