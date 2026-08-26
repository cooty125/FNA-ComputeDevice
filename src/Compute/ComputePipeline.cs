/* 
 * ComputePipeline
 * =====================================================================
 * FileName: ComputePipeline.cs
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
	public sealed unsafe class ComputePipeline : IDisposable
	{
		private ComputeDevice device;
		private IntPtr handle;
		private bool disposed;

		internal IntPtr Handle {
			get {
				return handle;
			}
		}


		internal ComputePipeline( ComputeDevice device, byte[ ] shaderCode, ComputeShaderFormat format, string entryPoint, uint readOnlyStorageBuffers, uint readWriteStorageBuffers, uint uniformBuffers, uint threadCountX, uint threadCountY, uint threadCountZ ) {
			if ( device == null ) {
				throw new ArgumentNullException( "device" );
			}

			if ( shaderCode == null || shaderCode.Length == 0 ) {
				throw new ArgumentException( "Shader code cannot be empty.", "shaderCode" );
			}

			if ( string.IsNullOrEmpty( entryPoint ) ) {
				throw new ArgumentException( "Entry point cannot be empty.", "entryPoint" );
			}

			device.ThrowIfDisposed( );
			this.device = device;

			byte[ ] entryPointBytes = System.Text.Encoding.UTF8.GetBytes( entryPoint + "\0" );

			fixed ( byte* shaderCodePtr = shaderCode )
			fixed ( byte* entryPointPtr = entryPointBytes )
			{
				SDL.SDL_GPUComputePipelineCreateInfo createInfo = new SDL.SDL_GPUComputePipelineCreateInfo( );

				createInfo.code_size = ( UIntPtr ) shaderCode.Length;
				createInfo.code = shaderCodePtr;
				createInfo.entrypoint = entryPointPtr;
				createInfo.format = GetSDLShaderFormat( format );

				createInfo.num_samplers = 0;
				createInfo.num_readonly_storage_textures = 0;
				createInfo.num_readonly_storage_buffers = readOnlyStorageBuffers;
				createInfo.num_readwrite_storage_textures = 0;
				createInfo.num_readwrite_storage_buffers = readWriteStorageBuffers;
				createInfo.num_uniform_buffers = uniformBuffers;

				createInfo.threadcount_x = threadCountX;
				createInfo.threadcount_y = threadCountY;
				createInfo.threadcount_z = threadCountZ;

				createInfo.props = 0;

				handle = SDL.SDL_CreateGPUComputePipeline(
					device.Handle,
					ref createInfo
				);
			}

			if ( handle == IntPtr.Zero ) {
				throw new InvalidOperationException( "Failed to create GPU compute pipeline: " + SDL.SDL_GetError( ) );
			}
		}

		private static SDL.SDL_GPUShaderFormat GetSDLShaderFormat( ComputeShaderFormat format ) {
			switch ( format ) {
				case ComputeShaderFormat.SpirV:
					return SDL.SDL_GPUShaderFormat.SDL_GPU_SHADERFORMAT_SPIRV;

				case ComputeShaderFormat.Dxil:
					return SDL.SDL_GPUShaderFormat.SDL_GPU_SHADERFORMAT_DXIL;

				case ComputeShaderFormat.Msl:
					return SDL.SDL_GPUShaderFormat.SDL_GPU_SHADERFORMAT_MSL;

				default:
					throw new ArgumentOutOfRangeException( "format" );
			}
		}

		public void Dispose( ) {
			if ( disposed ) {
				return;
			}

			if ( handle != IntPtr.Zero ) {
				SDL.SDL_ReleaseGPUComputePipeline( device.Handle, handle );
				handle = IntPtr.Zero;
			}

			disposed = true;
		}
	}
}
