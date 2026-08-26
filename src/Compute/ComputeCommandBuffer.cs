/* 
 * ComputeCommandBuffer
 * =====================================================================
 * FileName: ComputeCommandBuffer.cs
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
	public sealed class ComputeCommandBuffer
	{
		private ComputeDevice device;
		private IntPtr handle;
		private bool submitted;

		internal IntPtr Handle {
			get {
				return handle;
			}
		}

		internal ComputeCommandBuffer( ComputeDevice device ) {
			if ( device == null ) {
				throw new ArgumentNullException( "device" );
			}

			device.ThrowIfDisposed( );
			this.device = device;

			handle = SDL.SDL_AcquireGPUCommandBuffer( device.Handle );

			if ( handle == IntPtr.Zero ) {
				throw new InvalidOperationException( "Failed to acquire GPU command buffer: " + SDL.SDL_GetError( ) );
			}
		}

		//
		// UploadBuffer
		//
		public void UploadBuffer( ComputeTransferBuffer source, ComputeBuffer destination, uint sizeInBytes ) {
			UploadBuffer( source, 0, destination, 0, sizeInBytes );
		}
		public void UploadBuffer( ComputeTransferBuffer source, uint sourceOffset, ComputeBuffer destination, uint destinationOffset, uint sizeInBytes ) {
			ThrowIfSubmitted( );

			if ( source == null ) {
				throw new ArgumentNullException( "source" );
			}

			if ( destination == null ) {
				throw new ArgumentNullException( "destination" );
			}

			if ( source.Usage != ComputeTransferBufferUsage.Upload ) {
				throw new InvalidOperationException( "Source transfer buffer must have Upload usage." );
			}

			if ( sourceOffset + sizeInBytes > source.SizeInBytes ) {
				throw new ArgumentOutOfRangeException( "sizeInBytes" );
			}

			if ( destinationOffset + sizeInBytes > destination.SizeInBytes ) {
				throw new ArgumentOutOfRangeException( "sizeInBytes" );
			}

			SDL.SDL_GPUTransferBufferLocation sourceLocation = new SDL.SDL_GPUTransferBufferLocation( );
			sourceLocation.transfer_buffer = source.Handle;
			sourceLocation.offset = sourceOffset;

			SDL.SDL_GPUBufferRegion destinationRegion = new SDL.SDL_GPUBufferRegion( );
			destinationRegion.buffer = destination.Handle;
			destinationRegion.offset = destinationOffset;
			destinationRegion.size = sizeInBytes;

			IntPtr copyPass = SDL.SDL_BeginGPUCopyPass( handle );

			if ( copyPass == IntPtr.Zero ) {
				throw new InvalidOperationException( "Failed to begin GPU copy pass: " + SDL.SDL_GetError( ) );
			}

			SDL.SDL_UploadToGPUBuffer( copyPass, ref sourceLocation, ref destinationRegion, false );
			SDL.SDL_EndGPUCopyPass( copyPass );
		}
		//
		// DownloadBuffer
		//
		public void DownloadBuffer( ComputeBuffer source, ComputeTransferBuffer destination, uint sizeInBytes ) {
			DownloadBuffer( source, 0, destination, 0, sizeInBytes );
		}
		public void DownloadBuffer( ComputeBuffer source, uint sourceOffset, ComputeTransferBuffer destination, uint destinationOffset, uint sizeInBytes ) {
			ThrowIfSubmitted( );

			if ( source == null ) {
				throw new ArgumentNullException( "source" );
			}

			if ( destination == null ) {
				throw new ArgumentNullException( "destination" );
			}

			if ( destination.Usage != ComputeTransferBufferUsage.Download ) {
				throw new InvalidOperationException( "Destination transfer buffer must have Download usage." );
			}

			if ( sourceOffset + sizeInBytes > source.SizeInBytes ) {
				throw new ArgumentOutOfRangeException( "sizeInBytes" );
			}

			if ( destinationOffset + sizeInBytes > destination.SizeInBytes ) {
				throw new ArgumentOutOfRangeException( "sizeInBytes" );
			}

			SDL.SDL_GPUBufferRegion sourceRegion = new SDL.SDL_GPUBufferRegion( );
			sourceRegion.buffer = source.Handle;
			sourceRegion.offset = sourceOffset;
			sourceRegion.size = sizeInBytes;

			SDL.SDL_GPUTransferBufferLocation destinationLocation = new SDL.SDL_GPUTransferBufferLocation( );
			destinationLocation.transfer_buffer = destination.Handle;
			destinationLocation.offset = destinationOffset;

			IntPtr copyPass = SDL.SDL_BeginGPUCopyPass( handle );

			if ( copyPass == IntPtr.Zero ) {
				throw new InvalidOperationException( "Failed to begin GPU copy pass: " + SDL.SDL_GetError( ) );
			}

			SDL.SDL_DownloadFromGPUBuffer( copyPass, ref sourceRegion, ref destinationLocation );
			SDL.SDL_EndGPUCopyPass( copyPass );
		}

		//
		// Submit
		//
		public void Submit( ) {
			ThrowIfSubmitted( );

			if ( !SDL.SDL_SubmitGPUCommandBuffer( handle ) ) {
				throw new InvalidOperationException( "Failed to submit GPU command buffer: " + SDL.SDL_GetError( ) );
			}

			submitted = true;
			handle = IntPtr.Zero;
		}
		//
		// Dispatch
		//
		public void Dispatch( ComputePipeline pipeline, ComputeBuffer buffer, uint groupCountX, uint groupCountY, uint groupCountZ ) {
			ThrowIfSubmitted( );

			if ( pipeline == null ) {
				throw new ArgumentNullException( "pipeline" );
			}

			if ( buffer == null ) {
				throw new ArgumentNullException( "buffer" );
			}

			SDL.SDL_GPUStorageBufferReadWriteBinding[ ] bindings = new SDL.SDL_GPUStorageBufferReadWriteBinding[ 1 ];
			bindings[ 0 ].buffer = buffer.Handle;
			bindings[ 0 ].cycle = false;

			IntPtr computePass = SDL.SDL_BeginGPUComputePass( handle, null, 0, bindings, 1 );

			if ( computePass == IntPtr.Zero ) {
				throw new InvalidOperationException( "Failed to begin GPU compute pass: " + SDL.SDL_GetError( ) );
			}

			SDL.SDL_BindGPUComputePipeline( computePass, pipeline.Handle );

			SDL.SDL_DispatchGPUCompute( computePass, groupCountX, groupCountY, groupCountZ );

			SDL.SDL_EndGPUComputePass( computePass );
		}


		private void ThrowIfSubmitted( ) {
			if ( submitted || handle == IntPtr.Zero ) {
				throw new InvalidOperationException( "Compute command buffer has already been submitted." );
			}
		}
	}
}
