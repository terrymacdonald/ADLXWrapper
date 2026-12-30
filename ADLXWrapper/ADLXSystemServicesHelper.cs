using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;

namespace ADLXWrapper
{
    /// <summary>
    /// Helper wrapper over IADLXSystem exposing per-feature service accessors and GPU enumeration.
    /// </summary>
    public sealed unsafe class ADLXSystemServicesHelper : IDisposable
    {
        private readonly IADLXSystem* _system;
        private ComPtr<IADLXSystem1>? _system1;
        private ComPtr<IADLXSystem2>? _system2;
        private ComPtr<IADLXSystem3>? _system3;
        private ComPtr<IADLXDisplayServices>? _displayServices;
        private ComPtr<IADLXDesktopServices>? _desktopServices;
        private ComPtr<IADLX3DSettingsServices>? _threeDSettingsServices;
        private ComPtr<IADLXGPUTuningServices>? _gpuTuningServices;
        private ComPtr<IADLXPerformanceMonitoringServices>? _performanceMonitoringServices;
        private ComPtr<IADLXPowerTuningServices>? _powerTuningServices;
        private ComPtr<IADLXMultimediaServices>? _multimediaServices;
        private ComPtr<IADLXGPUsChangedHandling>? _gpusChangedHandling;
        private ComPtr<IADLXGPUAppsListChangedHandling>? _gpuAppsListChangedHandling;
        private bool _disposed;

        /// <summary>
        /// Creates a system-services helper from an ADLX system pointer.
        /// </summary>
        /// <param name="system">Native ADLX system pointer.</param>
        /// <param name="addRef">Ignored; kept for API compatibility. IADLXSystem is not ref-counted.</param>
        public ADLXSystemServicesHelper(IADLXSystem* system, bool addRef = false)
        {
            if (system == null) throw new ArgumentNullException(nameof(system));
            // IADLXSystem is a singleton and not ref-counted; do not AddRef/Release.
            _system = system;
        }

        /// <summary>
        /// Returns the most capable available system interface (IADLXSystem3, then 2, then 1, else base).
        /// Caller must not Release the returned pointer.
        /// </summary>
        /// <returns>Native system interface pointer owned by this helper.</returns>
        /// <exception cref="ObjectDisposedException">If the helper has been disposed.</exception>
        internal IADLXSystem* GetSystemServicesNative()
        {
            ThrowIfDisposed();

            // Prefer the most capable interface available.
            if (TryGetSystem3(out var system3) && system3 != null)
            {
                return (IADLXSystem*)system3;
            }

            if (TryGetSystem2(out var system2) && system2 != null)
            {
                return (IADLXSystem*)system2;
            }

            if (TryGetSystem1(out var system1) && system1 != null)
            {
                return (IADLXSystem*)system1;
            }

            return _system;
        }

        /// <summary>
        /// Returns an AddRef'd handle to the system services interface for external ownership.
        /// </summary>
        /// <returns>Managed handle to the native system interface.</returns>
        /// <exception cref="ObjectDisposedException">If the helper has been disposed.</exception>
        internal ADLXInterfaceHandle GetSystemServicesHandle()
        {
            ThrowIfDisposed();
            return ADLXInterfaceHandle.FromNonRefCounted(GetSystemServicesNative());
        }

        /// <summary>
        /// Gets the native display services interface, querying lazily if needed.
        /// </summary>
        /// <returns>Native display services pointer owned by this helper.</returns>
        /// <exception cref="ADLXException">If display services are unsupported or retrieval fails.</exception>
        /// <exception cref="ObjectDisposedException">If the helper has been disposed.</exception>
        internal IADLXDisplayServices* GetDisplayServicesNative()
        {
            ThrowIfDisposed();
            using (ADLXSync.EnterRead())
            {
                return EnsureDisplayServices();
            }
        }

        /// <summary>
        /// Returns an AddRef'd handle to the display services interface for external ownership.
        /// </summary>
        /// <returns>Managed handle to the native display services interface.</returns>
        /// <exception cref="ADLXException">If display services are unsupported or retrieval fails.</exception>
        /// <exception cref="ObjectDisposedException">If the helper has been disposed.</exception>
        internal ADLXInterfaceHandle GetDisplayServicesHandle()
        {
            return ADLXInterfaceHandle.From(GetDisplayServicesNative(), addRef: true);
        }

        /// <summary>
        /// Tries to get the native display services interface without throwing when unsupported.
        /// </summary>
        /// <returns>True if services are available; false when not supported.</returns>
        internal bool TryGetDisplayServicesNative(out IADLXDisplayServices* services)
        {
            try
            {
                services = GetDisplayServicesNative();
                return true;
            }
            catch (ADLXException ex) when (ex.Result == ADLX_RESULT.ADLX_NOT_SUPPORTED)
            {
                services = null;
                return false;
            }
        }

        /// <summary>
        /// Creates a managed display-services helper with shared system lifetime.
        /// </summary>
        /// <returns>Display services helper wrapping native interfaces.</returns>
        /// <exception cref="ADLXException">If display/desktop services are unsupported or retrieval fails.</exception>
        /// <exception cref="ObjectDisposedException">If the helper has been disposed.</exception>
        public ADLXDisplayServicesHelper GetDisplayServices()
        {
            ThrowIfDisposed();
            var displayServices = GetDisplayServicesNative();
            var desktopServices = GetDesktopServicesNative();
            return new ADLXDisplayServicesHelper(displayServices, desktopServices, addRefDisplayServices: true, addRefDesktopServices: true);
        }

        /// <summary>
        /// Gets the native desktop services interface, querying lazily if needed.
        /// </summary>
        /// <returns>Native desktop services pointer owned by this helper.</returns>
        /// <exception cref="ADLXException">If desktop services are unsupported or retrieval fails.</exception>
        /// <exception cref="ObjectDisposedException">If the helper has been disposed.</exception>
        internal IADLXDesktopServices* GetDesktopServicesNative()
        {
            ThrowIfDisposed();
            using (ADLXSync.EnterRead())
            {
                return EnsureDesktopServices();
            }
        }

        /// <summary>
        /// Returns an AddRef'd handle to the desktop services interface for external ownership.
        /// </summary>
        /// <returns>Managed handle to the native desktop services interface.</returns>
        /// <exception cref="ADLXException">If desktop services are unsupported or retrieval fails.</exception>
        /// <exception cref="ObjectDisposedException">If the helper has been disposed.</exception>
        internal ADLXInterfaceHandle GetDesktopServicesHandle()
        {
            return ADLXInterfaceHandle.From(GetDesktopServicesNative(), addRef: true);
        }

        /// <summary>
        /// Tries to get the native desktop services interface without throwing when unsupported.
        /// </summary>
        /// <returns>True if services are available; false when not supported.</returns>
        internal bool TryGetDesktopServicesNative(out IADLXDesktopServices* services)
        {
            try
            {
                services = GetDesktopServicesNative();
                return true;
            }
            catch (ADLXException ex) when (ex.Result == ADLX_RESULT.ADLX_NOT_SUPPORTED)
            {
                services = null;
                return false;
            }
        }

        /// <summary>
        /// Creates a managed desktop-services helper with shared system lifetime.
        /// </summary>
        /// <returns>Desktop services helper wrapping native interfaces.</returns>
        /// <exception cref="ADLXException">If desktop/display services are unsupported or retrieval fails.</exception>
        /// <exception cref="ObjectDisposedException">If the helper has been disposed.</exception>
        public ADLXDesktopServicesHelper GetDesktopServices()
        {
            ThrowIfDisposed();
            var desktopServices = GetDesktopServicesNative();
            var displayServices = GetDisplayServicesNative();
            return new ADLXDesktopServicesHelper(desktopServices, displayServices, addRefDesktopServices: true, addRefDisplayServices: true, system: _system);
        }

        /// <summary>
        /// Gets the native 3D settings services interface, querying lazily if needed.
        /// </summary>
        /// <returns>Native 3D settings services pointer owned by this helper.</returns>
        /// <exception cref="ADLXException">If 3D settings services are unsupported or retrieval fails.</exception>
        /// <exception cref="ObjectDisposedException">If the helper has been disposed.</exception>
        internal IADLX3DSettingsServices* Get3DSettingsServicesNative()
        {
            ThrowIfDisposed();
            using (ADLXSync.EnterRead())
            {
                return Ensure3DSettingsServices();
            }
        }

        /// <summary>
        /// Returns an AddRef'd handle to the 3D settings services interface for external ownership.
        /// </summary>
        /// <returns>Managed handle to the native 3D settings services interface.</returns>
        /// <exception cref="ADLXException">If 3D settings services are unsupported or retrieval fails.</exception>
        /// <exception cref="ObjectDisposedException">If the helper has been disposed.</exception>
        internal ADLXInterfaceHandle Get3DSettingsServicesHandle()
        {
            return ADLXInterfaceHandle.From(Get3DSettingsServicesNative(), addRef: true);
        }

        /// <summary>
        /// Tries to get the native 3D settings services interface without throwing when unsupported.
        /// </summary>
        /// <returns>True if services are available; false when not supported.</returns>
        internal bool TryGet3DSettingsServicesNative(out IADLX3DSettingsServices* services)
        {
            try
            {
                services = Get3DSettingsServicesNative();
                return true;
            }
            catch (ADLXException ex) when (ex.Result == ADLX_RESULT.ADLX_NOT_SUPPORTED)
            {
                services = null;
                return false;
            }
        }

        /// <summary>
        /// Creates a managed 3D settings helper with shared system lifetime.
        /// </summary>
        /// <returns>3D settings services helper wrapping native interfaces.</returns>
        /// <exception cref="ADLXException">If 3D settings services are unsupported or retrieval fails.</exception>
        /// <exception cref="ObjectDisposedException">If the helper has been disposed.</exception>
        public ADLX3DSettingsServicesHelper Get3DSettingsServices()
        {
            ThrowIfDisposed();
            var services = Get3DSettingsServicesNative();
            return new ADLX3DSettingsServicesHelper(services, addRef: true, system: _system);
        }

        /// <summary>
        /// Creates a managed helper for Variable Graphics Memory options.
        /// </summary>
        /// <exception cref="ADLXException">If Variable Graphics Memory is unsupported or unavailable.</exception>
        /// <exception cref="ObjectDisposedException">If the helper has been disposed.</exception>
        public ADLXVariableGraphicsMemoryHelper GetVariableGraphicsMemory()
        {
            ThrowIfDisposed();
            using var _sync = ADLXSync.EnterRead();
            var system3 = GetSystem3();
            IADLXVariableGraphicsMemory* variableGraphicsMemory = null;
            var result = system3->GetVariableGraphicsMemory(&variableGraphicsMemory);
            if (result == ADLX_RESULT.ADLX_NOT_SUPPORTED || variableGraphicsMemory == null)
                throw new ADLXException(ADLX_RESULT.ADLX_NOT_SUPPORTED, "Variable Graphics Memory is not supported by this ADLX system");
            if (result != ADLX_RESULT.ADLX_OK)
                throw new ADLXException(result, "Failed to get Variable Graphics Memory");

            return new ADLXVariableGraphicsMemoryHelper(variableGraphicsMemory);
        }

        /// <summary>
        /// Gets the native GPU tuning services interface, querying lazily if needed.
        /// </summary>
        /// <returns>Native GPU tuning services pointer owned by this helper.</returns>
        /// <exception cref="ADLXException">If GPU tuning services are unsupported or retrieval fails.</exception>
        /// <exception cref="ObjectDisposedException">If the helper has been disposed.</exception>
        internal IADLXGPUTuningServices* GetGPUTuningServicesNative()
        {
            ThrowIfDisposed();
            using (ADLXSync.EnterRead())
            {
                return EnsureGPUTuningServices();
            }
        }

        /// <summary>
        /// Returns an AddRef'd handle to the GPU tuning services interface for external ownership.
        /// </summary>
        /// <returns>Managed handle to the native GPU tuning services interface.</returns>
        /// <exception cref="ADLXException">If GPU tuning services are unsupported or retrieval fails.</exception>
        /// <exception cref="ObjectDisposedException">If the helper has been disposed.</exception>
        internal ADLXInterfaceHandle GetGPUTuningServicesHandle()
        {
            return ADLXInterfaceHandle.From(GetGPUTuningServicesNative(), addRef: true);
        }

        /// <summary>
        /// Tries to get the native GPU tuning services interface without throwing when unsupported.
        /// </summary>
        /// <returns>True if services are available; false when not supported.</returns>
        internal bool TryGetGPUTuningServicesNative(out IADLXGPUTuningServices* services)
        {
            try
            {
                services = GetGPUTuningServicesNative();
                return true;
            }
            catch (ADLXException ex) when (ex.Result == ADLX_RESULT.ADLX_NOT_SUPPORTED)
            {
                services = null;
                return false;
            }
        }

        /// <summary>
        /// Creates a managed GPU tuning helper with shared system lifetime.
        /// </summary>
        /// <returns>GPU tuning services helper wrapping native interfaces.</returns>
        /// <exception cref="ADLXException">If GPU tuning services are unsupported or retrieval fails.</exception>
        /// <exception cref="ObjectDisposedException">If the helper has been disposed.</exception>
        public ADLXGPUTuningServicesHelper GetGPUTuningServices()
        {
            ThrowIfDisposed();
            var services = GetGPUTuningServicesNative();
            return new ADLXGPUTuningServicesHelper(services, addRef: true, system: _system);
        }

        /// <summary>
        /// Gets the native performance monitoring services interface, querying lazily if needed.
        /// </summary>
        /// <returns>Native performance monitoring services pointer owned by this helper.</returns>
        /// <exception cref="ADLXException">If performance monitoring services are unsupported or retrieval fails.</exception>
        /// <exception cref="ObjectDisposedException">If the helper has been disposed.</exception>
        internal IADLXPerformanceMonitoringServices* GetPerformanceMonitoringServicesNative()
        {
            ThrowIfDisposed();
            using (ADLXSync.EnterRead())
            {
                return EnsurePerformanceMonitoringServices();
            }
        }

        /// <summary>
        /// Returns an AddRef'd handle to the performance monitoring services interface for external ownership.
        /// </summary>
        /// <returns>Managed handle to the native performance monitoring services interface.</returns>
        /// <exception cref="ADLXException">If performance monitoring services are unsupported or retrieval fails.</exception>
        /// <exception cref="ObjectDisposedException">If the helper has been disposed.</exception>
        internal ADLXInterfaceHandle GetPerformanceMonitoringServicesHandle()
        {
            return ADLXInterfaceHandle.From(GetPerformanceMonitoringServicesNative(), addRef: true);
        }

        /// <summary>
        /// Tries to get the native performance monitoring services without throwing when unsupported.
        /// </summary>
        /// <returns>True if services are available; false when not supported.</returns>
        internal bool TryGetPerformanceMonitoringServicesNative(out IADLXPerformanceMonitoringServices* services)
        {
            try
            {
                services = GetPerformanceMonitoringServicesNative();
                return true;
            }
            catch (ADLXException ex) when (ex.Result == ADLX_RESULT.ADLX_NOT_SUPPORTED)
            {
                services = null;
                return false;
            }
        }

        /// <summary>
        /// Creates a managed performance monitoring helper with shared system lifetime.
        /// </summary>
        /// <returns>Performance monitoring services helper wrapping native interfaces.</returns>
        /// <exception cref="ADLXException">If performance monitoring services are unsupported or retrieval fails.</exception>
        /// <exception cref="ObjectDisposedException">If the helper has been disposed.</exception>
        public ADLXPerformanceMonitoringServicesHelper GetPerformanceMonitoringServices()
        {
            ThrowIfDisposed();
            var services = GetPerformanceMonitoringServicesNative();
            return new ADLXPerformanceMonitoringServicesHelper(services, addRef: true, system: _system);
        }

        /// <summary>
        /// Gets the native power tuning services interface, querying lazily if needed.
        /// </summary>
        /// <returns>Native power tuning services pointer owned by this helper.</returns>
        /// <exception cref="ADLXException">If power tuning services are unsupported or retrieval fails.</exception>
        /// <exception cref="ObjectDisposedException">If the helper has been disposed.</exception>
        internal IADLXPowerTuningServices* GetPowerTuningServicesNative()
        {
            ThrowIfDisposed();
            using (ADLXSync.EnterRead())
            {
                return EnsurePowerTuningServices();
            }
        }

        /// <summary>
        /// Returns an AddRef'd handle to the power tuning services interface for external ownership.
        /// </summary>
        /// <returns>Managed handle to the native power tuning services interface.</returns>
        /// <exception cref="ADLXException">If power tuning services are unsupported or retrieval fails.</exception>
        /// <exception cref="ObjectDisposedException">If the helper has been disposed.</exception>
        internal ADLXInterfaceHandle GetPowerTuningServicesHandle()
        {
            return ADLXInterfaceHandle.From(GetPowerTuningServicesNative(), addRef: true);
        }

        /// <summary>
        /// Tries to get the native power tuning services without throwing when unsupported.
        /// </summary>
        /// <returns>True if services are available; false when not supported.</returns>
        internal bool TryGetPowerTuningServicesNative(out IADLXPowerTuningServices* services)
        {
            try
            {
                services = GetPowerTuningServicesNative();
                return true;
            }
            catch (ADLXException ex) when (ex.Result == ADLX_RESULT.ADLX_NOT_SUPPORTED)
            {
                services = null;
                return false;
            }
        }

        /// <summary>
        /// Creates a managed power tuning helper with shared system lifetime.
        /// </summary>
        /// <returns>Power tuning services helper wrapping native interfaces.</returns>
        /// <exception cref="ADLXException">If power tuning services are unsupported or retrieval fails.</exception>
        /// <exception cref="ObjectDisposedException">If the helper has been disposed.</exception>
        public ADLXPowerTuningServicesHelper GetPowerTuningServices()
        {
            ThrowIfDisposed();
            var services = GetPowerTuningServicesNative();
            return new ADLXPowerTuningServicesHelper(services, addRef: true);
        }

        /// <summary>
        /// Tries to create a managed power tuning helper without throwing when services are unsupported.
        /// </summary>
        /// <param name="helper">The helper to dispose when available; null when services are unsupported.</param>
        /// <returns>True when services are available; false only when not supported.</returns>
        /// <exception cref="ADLXException">If retrieval fails for a reason other than unsupported services.</exception>
        /// <exception cref="ObjectDisposedException">If the system helper has been disposed.</exception>
        public bool TryGetPowerTuningServices([NotNullWhen(true)] out ADLXPowerTuningServicesHelper? helper)
        {
            if (!TryGetPowerTuningServicesNative(out var services))
            {
                helper = null;
                return false;
            }

            helper = new ADLXPowerTuningServicesHelper(services, addRef: true);
            return true;
        }

        /// <summary>
        /// Gets the native multimedia services interface, querying lazily if needed.
        /// </summary>
        /// <returns>Native multimedia services pointer owned by this helper.</returns>
        /// <exception cref="ADLXException">If multimedia services are unsupported or retrieval fails.</exception>
        /// <exception cref="ObjectDisposedException">If the helper has been disposed.</exception>
        internal IADLXMultimediaServices* GetMultimediaServicesNative()
        {
            ThrowIfDisposed();
            using (ADLXSync.EnterRead())
            {
                return EnsureMultimediaServices();
            }
        }

        /// <summary>
        /// Returns an AddRef'd handle to the multimedia services interface for external ownership.
        /// </summary>
        /// <returns>Managed handle to the native multimedia services interface.</returns>
        /// <exception cref="ADLXException">If multimedia services are unsupported or retrieval fails.</exception>
        /// <exception cref="ObjectDisposedException">If the helper has been disposed.</exception>
        internal ADLXInterfaceHandle GetMultimediaServicesHandle()
        {
            return ADLXInterfaceHandle.From(GetMultimediaServicesNative(), addRef: true);
        }

        /// <summary>
        /// Tries to get the native multimedia services without throwing when unsupported.
        /// </summary>
        /// <returns>True if services are available; false when not supported.</returns>
        internal bool TryGetMultimediaServicesNative(out IADLXMultimediaServices* services)
        {
            try
            {
                services = GetMultimediaServicesNative();
                return true;
            }
            catch (ADLXException ex) when (ex.Result == ADLX_RESULT.ADLX_NOT_SUPPORTED)
            {
                services = null;
                return false;
            }
        }

        /// <summary>
        /// Creates a managed multimedia services helper with shared system lifetime.
        /// </summary>
        /// <returns>Multimedia services helper wrapping native interfaces.</returns>
        /// <exception cref="ADLXException">If multimedia services are unsupported or retrieval fails.</exception>
        /// <exception cref="ObjectDisposedException">If the helper has been disposed.</exception>
        public ADLXMultimediaServicesHelper GetMultimediaServices()
        {
            ThrowIfDisposed();
            var services = GetMultimediaServicesNative();
            return new ADLXMultimediaServicesHelper(services, addRef: true, system: _system);
        }

        /// <summary>
        /// Tries to create a managed multimedia helper without throwing when services are unsupported.
        /// </summary>
        /// <param name="helper">The helper to dispose when available; null when services are unsupported.</param>
        /// <returns>True when services are available; false only when not supported.</returns>
        /// <exception cref="ADLXException">If retrieval fails for a reason other than unsupported services.</exception>
        /// <exception cref="ObjectDisposedException">If the system helper has been disposed.</exception>
        public bool TryGetMultimediaServices([NotNullWhen(true)] out ADLXMultimediaServicesHelper? helper)
        {
            if (!TryGetMultimediaServicesNative(out var services))
            {
                helper = null;
                return false;
            }

            helper = new ADLXMultimediaServicesHelper(services, addRef: true, system: _system);
            return true;
        }

        /// <summary>
        /// Gets the native GPU change handling interface (for GPU list/display change events).
        /// </summary>
        /// <returns>Native GPU change handling pointer owned by this helper.</returns>
        /// <exception cref="ADLXException">If change handling is unsupported or retrieval fails.</exception>
        /// <exception cref="ObjectDisposedException">If the helper has been disposed.</exception>
        internal IADLXGPUsChangedHandling* GetGPUsChangedHandlingNative()
        {
            ThrowIfDisposed();
            using (ADLXSync.EnterRead())
            {
                return EnsureGPUsChangedHandling();
            }
        }

        /// <summary>
        /// Returns an AddRef'd handle to the GPU change handling interface for external ownership.
        /// </summary>
        /// <returns>Managed handle to the native GPU change handling interface.</returns>
        /// <exception cref="ADLXException">If change handling is unsupported or retrieval fails.</exception>
        /// <exception cref="ObjectDisposedException">If the helper has been disposed.</exception>
        internal ADLXInterfaceHandle GetGPUsChangedHandling()
        {
            return ADLXInterfaceHandle.From(GetGPUsChangedHandlingNative(), addRef: true);
        }

        /// <summary>
        /// Gets the native GPU applications list change handling interface (IADLXSystem2).
        /// </summary>
        /// <returns>Native GPU apps list change handling pointer owned by this helper.</returns>
        /// <exception cref="ADLXException">If the extended interface is unsupported or retrieval fails.</exception>
        /// <exception cref="ObjectDisposedException">If the helper has been disposed.</exception>
        internal IADLXGPUAppsListChangedHandling* GetGPUAppsListChangedHandlingNative()
        {
            ThrowIfDisposed();
            using (ADLXSync.EnterRead())
            {
                return EnsureGPUAppsListChangedHandling();
            }
        }

        /// <summary>
        /// Returns an AddRef'd handle to the GPU applications list change handling interface for external ownership.
        /// </summary>
        /// <returns>Managed handle to the native GPU apps list change handling interface.</returns>
        /// <exception cref="ADLXException">If the extended interface is unsupported or retrieval fails.</exception>
        /// <exception cref="ObjectDisposedException">If the helper has been disposed.</exception>
        internal ADLXInterfaceHandle GetGPUAppsListChangedHandling()
        {
            return ADLXInterfaceHandle.From(GetGPUAppsListChangedHandlingNative(), addRef: true);
        }

        /// <summary>
        /// Enumerates GPU facades with display/desktop helpers wired in.
        /// </summary>
        /// <returns>List of managed GPU facades. Callers must Dispose each GPU when finished.</returns>
        /// <exception cref="ADLXException">If enumeration is unsupported or fails.</exception>
        /// <exception cref="ObjectDisposedException">If the helper has been disposed.</exception>
        public IReadOnlyList<ADLXGPU> EnumerateADLXGPUs()
        {
            ThrowIfDisposed();
            var displayServices = GetDisplayServicesNative();
            var desktopServices = GetDesktopServicesNative();

            IADLXGPUList* pGpuList = null;
            var result = _system->GetGPUs(&pGpuList);
            if (result == ADLX_RESULT.ADLX_NOT_SUPPORTED || pGpuList == null)
                throw new ADLXException(ADLX_RESULT.ADLX_NOT_SUPPORTED, "GPU enumeration not supported by this ADLX system");
            if (result != ADLX_RESULT.ADLX_OK)
                throw new ADLXException(result, "Failed to enumerate GPUs");

            var facades = new List<ADLXGPU>();
            using var gpuList = new ComPtr<IADLXGPUList>(pGpuList);
            var count = gpuList.Get()->Size();
            for (uint i = 0; i < count; i++)
            {
                IADLXGPU* pGpu = null;
                gpuList.Get()->At(i, &pGpu);
                facades.Add(new ADLXGPU(pGpu, displayServices, desktopServices));
            }

            return facades;
        }

        /// <summary>
        /// Enumerates display facades via the display services helper.
        /// </summary>
        /// <returns>List of managed displays.</returns>
        /// <exception cref="ADLXException">If enumeration fails.</exception>
        /// <exception cref="ObjectDisposedException">If the helper has been disposed.</exception>
        public IReadOnlyList<ADLXDisplay> EnumerateDisplays()
        {
            ThrowIfDisposed();
            // Use fresh display services each call (matches native test pattern).
            using (ADLXSync.EnterRead())
            {
                IADLXDisplayServices* services = null;
                var result = _system->GetDisplaysServices(&services);
                if (result == ADLX_RESULT.ADLX_NOT_SUPPORTED || services == null)
                    throw new ADLXException(ADLX_RESULT.ADLX_NOT_SUPPORTED, "Display services not supported by this ADLX system");
                if (result != ADLX_RESULT.ADLX_OK)
                    throw new ADLXException(result, "Failed to get display services");

                uint numDisplays = 0;
                result = services->GetNumberOfDisplays(&numDisplays);
                if (result == ADLX_RESULT.ADLX_NOT_SUPPORTED)
                    throw new ADLXException(ADLX_RESULT.ADLX_NOT_SUPPORTED, "Display count not supported by this ADLX system");
                if (result != ADLX_RESULT.ADLX_OK)
                    throw new ADLXException(result, "Failed to get display count");

                IADLXDisplayList* pDisplayList = null;
                result = services->GetDisplays(&pDisplayList);
                if (result == ADLX_RESULT.ADLX_NOT_SUPPORTED || pDisplayList == null)
                    throw new ADLXException(ADLX_RESULT.ADLX_NOT_SUPPORTED, "Display enumeration not supported by this ADLX system");
                if (result != ADLX_RESULT.ADLX_OK)
                    throw new ADLXException(result, "Failed to enumerate displays");

                var displays = new List<ADLXDisplay>();
                using var displayList = new ComPtr<IADLXDisplayList>(pDisplayList);
                var count = displayList.Get()->Size();
                if (count == 0)
                    throw new ADLXException(ADLX_RESULT.ADLX_NOT_SUPPORTED, "No displays returned by ADLX.");

                for (uint i = 0; i < count; i++)
                {
                    IADLXDisplay* pDisplay = null;
                    var atResult = displayList.Get()->At(i, &pDisplay);
                    if (atResult != ADLX_RESULT.ADLX_OK || pDisplay == null)
                    {
                        if (pDisplay != null)
                            ADLXUtils.ReleaseInterface((IntPtr)pDisplay);
                        throw new ADLXException(atResult, "Failed to access display from list");
                    }

                    displays.Add(new ADLXDisplay(services, pDisplay, GetDesktopServicesNative()));
                }

                return displays;
            }
        }

        /// <summary>
        /// Enumerates displays that are part of an active desktop (in use) via the display services helper.
        /// </summary>
        /// <returns>List of managed displays in use.</returns>
        /// <exception cref="ADLXException">If enumeration fails.</exception>
        /// <exception cref="ObjectDisposedException">If the helper has been disposed.</exception>
        public IReadOnlyList<ADLXDisplay> EnumerateDisplaysInUse()
        {
            ThrowIfDisposed();
            using (ADLXSync.EnterRead())
            {
                // Fresh services to avoid stale pointers.
                IADLXDisplayServices* displayServices = null;
                var dispResult = _system->GetDisplaysServices(&displayServices);
                if (dispResult == ADLX_RESULT.ADLX_NOT_SUPPORTED || displayServices == null)
                    throw new ADLXException(ADLX_RESULT.ADLX_NOT_SUPPORTED, "Display services not supported by this ADLX system");
                if (dispResult != ADLX_RESULT.ADLX_OK)
                    throw new ADLXException(dispResult, "Failed to get display services");

                IADLXDesktopServices* desktopServices = null;
                var deskResult = _system->GetDesktopsServices(&desktopServices);
                if (deskResult == ADLX_RESULT.ADLX_NOT_SUPPORTED || desktopServices == null)
                    throw new ADLXException(ADLX_RESULT.ADLX_NOT_SUPPORTED, "Desktop services not supported by this ADLX system");
                if (deskResult != ADLX_RESULT.ADLX_OK)
                    throw new ADLXException(deskResult, "Failed to get desktop services");

                // Collect active display IDs from desktops.
                var activeIds = new HashSet<ulong>();
                IADLXDesktopList* pDesktopList = null;
                var desktopsResult = desktopServices->GetDesktops(&pDesktopList);
                if (desktopsResult == ADLX_RESULT.ADLX_NOT_SUPPORTED || pDesktopList == null)
                    throw new ADLXException(ADLX_RESULT.ADLX_NOT_SUPPORTED, "Desktop enumeration not supported by this ADLX system");
                if (desktopsResult != ADLX_RESULT.ADLX_OK)
                    throw new ADLXException(desktopsResult, "Failed to enumerate desktops while filtering displays in use");

                using (var desktopList = new ComPtr<IADLXDesktopList>(pDesktopList))
                {
                    for (uint i = 0; i < desktopList.Get()->Size(); i++)
                    {
                        IADLXDesktop* pDesktop = null;
                        var itemResult = desktopList.Get()->At(i, &pDesktop);
                        if (itemResult != ADLX_RESULT.ADLX_OK || pDesktop == null)
                        {
                            if (pDesktop != null)
                                ADLXUtils.ReleaseInterface((IntPtr)pDesktop);
                            throw new ADLXException(itemResult, "Failed to access desktop while filtering displays in use");
                        }

                        IADLXDisplayList* pDisplayList = null;
                        var desktopDisplaysResult = pDesktop->GetDisplays(&pDisplayList);
                        if (desktopDisplaysResult == ADLX_RESULT.ADLX_NOT_SUPPORTED || pDisplayList == null)
                        {
                            ADLXUtils.ReleaseInterface((IntPtr)pDesktop);
                            throw new ADLXException(ADLX_RESULT.ADLX_NOT_SUPPORTED, "Display enumeration for desktop not supported by this ADLX system");
                        }
                        if (desktopDisplaysResult != ADLX_RESULT.ADLX_OK)
                        {
                            ADLXUtils.ReleaseInterface((IntPtr)pDesktop);
                            throw new ADLXException(desktopDisplaysResult, "Failed to enumerate displays for desktop");
                        }

                        using var displayList = new ComPtr<IADLXDisplayList>(pDisplayList);
                        var displayCount = displayList.Get()->Size();
                        for (uint d = 0; d < displayCount; d++)
                        {
                            IADLXDisplay* pDisplay = null;
                            displayList.Get()->At(d, &pDisplay);
                            using var display = new ComPtr<IADLXDisplay>(pDisplay);
                            nuint uid = 0;
                            display.Get()->UniqueId(&uid);
                            activeIds.Add((ulong)uid);
                        }

                        ADLXUtils.ReleaseInterface((IntPtr)pDesktop);
                    }
                }

                // Enumerate all displays and filter.
                IADLXDisplayList* pAllDisplays = null;
                var displaysResult = displayServices->GetDisplays(&pAllDisplays);
                if (displaysResult == ADLX_RESULT.ADLX_NOT_SUPPORTED || pAllDisplays == null)
                    throw new ADLXException(ADLX_RESULT.ADLX_NOT_SUPPORTED, "Display enumeration not supported by this ADLX system");
                if (displaysResult != ADLX_RESULT.ADLX_OK)
                    throw new ADLXException(displaysResult, "Failed to enumerate displays");

                var displaysInUse = new List<ADLXDisplay>();
                using var allDisplays = new ComPtr<IADLXDisplayList>(pAllDisplays);
                for (uint i = 0; i < allDisplays.Get()->Size(); i++)
                {
                    IADLXDisplay* pDisplay = null;
                    var itemResult = allDisplays.Get()->At(i, &pDisplay);
                    if (itemResult != ADLX_RESULT.ADLX_OK || pDisplay == null)
                    {
                        if (pDisplay != null)
                            ADLXUtils.ReleaseInterface((IntPtr)pDisplay);
                        throw new ADLXException(itemResult, "Failed to access display from list");
                    }

                    nuint uid = 0;
                    pDisplay->UniqueId(&uid);
                    if (activeIds.Contains((ulong)uid))
                    {
                        displaysInUse.Add(new ADLXDisplay(displayServices, pDisplay, desktopServices));
                    }
                    else
                    {
                        ADLXUtils.ReleaseInterface((IntPtr)pDisplay);
                    }
                }

                return displaysInUse;
            }
        }

        /// <summary>
        /// Enumerates desktop facades via the desktop services helper.
        /// </summary>
        /// <returns>List of managed desktops.</returns>
        /// <exception cref="ADLXException">If enumeration fails.</exception>
        /// <exception cref="ObjectDisposedException">If the helper has been disposed.</exception>
        public IReadOnlyList<ADLXDesktop> EnumerateDesktops()
        {
            ThrowIfDisposed();
            using (ADLXSync.EnterRead())
            {
                IADLXDesktopServices* desktopServices = null;
                var deskResult = _system->GetDesktopsServices(&desktopServices);
                if (deskResult == ADLX_RESULT.ADLX_NOT_SUPPORTED || desktopServices == null)
                    throw new ADLXException(ADLX_RESULT.ADLX_NOT_SUPPORTED, "Desktop services not supported by this ADLX system");
                if (deskResult != ADLX_RESULT.ADLX_OK)
                    throw new ADLXException(deskResult, "Failed to get desktop services");

                uint numDesktops = 0;
                var countResult = desktopServices->GetNumberOfDesktops(&numDesktops);
                if (countResult == ADLX_RESULT.ADLX_NOT_SUPPORTED)
                    throw new ADLXException(ADLX_RESULT.ADLX_NOT_SUPPORTED, "Desktop count not supported by this ADLX system");
                if (countResult != ADLX_RESULT.ADLX_OK)
                    throw new ADLXException(countResult, "Failed to get desktop count");

                IADLXDesktopList* pDesktopList = null;
                var listResult = desktopServices->GetDesktops(&pDesktopList);
                if (listResult == ADLX_RESULT.ADLX_NOT_SUPPORTED || pDesktopList == null)
                    throw new ADLXException(ADLX_RESULT.ADLX_NOT_SUPPORTED, "Desktop enumeration not supported by this ADLX system");
                if (listResult != ADLX_RESULT.ADLX_OK)
                    throw new ADLXException(listResult, "Failed to enumerate desktops");

                var desktops = new List<ADLXDesktop>();
                using var desktopList = new ComPtr<IADLXDesktopList>(pDesktopList);
                var displayServices = GetDisplayServicesNative();
                for (uint i = 0; i < desktopList.Get()->Size(); i++)
                {
                    IADLXDesktop* pDesktop = null;
                    var atResult = desktopList.Get()->At(i, &pDesktop);
                    if (atResult != ADLX_RESULT.ADLX_OK || pDesktop == null)
                    {
                        if (pDesktop != null)
                            ADLXUtils.ReleaseInterface((IntPtr)pDesktop);
                        throw new ADLXException(atResult, "Failed to access desktop from list");
                    }

                    desktops.Add(new ADLXDesktop(desktopServices, pDesktop, displayServices));
                }

                return desktops;
            }
        }

        /// <summary>
        /// Enumerates GPU native handles (AddRef'd for caller ownership).
        /// </summary>
        /// <returns>Array of native GPU interface handles.</returns>
        /// <exception cref="ADLXException">If enumeration fails.</exception>
        /// <exception cref="ObjectDisposedException">If the helper has been disposed.</exception>
        internal ADLXInterfaceHandle[] EnumerateGPUsHandle()
        {
            ThrowIfDisposed();
            IADLXGPUList* pGpuList = null;
            var result = _system->GetGPUs(&pGpuList);
            if (result != ADLX_RESULT.ADLX_OK)
                throw new ADLXException(result, "Failed to enumerate GPUs");

            using var gpuList = new ComPtr<IADLXGPUList>(pGpuList);
            var count = gpuList.Get()->Size();
            var handles = new ADLXInterfaceHandle[count];

            for (uint i = 0; i < count; i++)
            {
                IADLXGPU* pGpu = null;
                gpuList.Get()->At(i, &pGpu);
                handles[i] = ADLXInterfaceHandle.From(pGpu, addRef: false);
            }

            return handles;
        }

        /// <summary>
        /// Enumerates GPU DTOs with identity and capability information.
        /// </summary>
        /// <returns>Sequence of GPU info records.</returns>
        /// <exception cref="ADLXException">If enumeration is unsupported or fails.</exception>
        /// <exception cref="ObjectDisposedException">If the helper has been disposed.</exception>
        public IEnumerable<GpuDto> EnumerateGPUs()
        {
            ThrowIfDisposed();
            using var gpuList = new ComPtr<IADLXGPUList>(EnumerateGPUsNative());
            var count = gpuList.Get()->Size();
            var results = new List<GpuDto>((int)count);
            for (uint i = 0; i < count; i++)
            {
                IADLXGPU* pGpu = null;
                gpuList.Get()->At(i, &pGpu);
                using var gpu = new ComPtr<IADLXGPU>(pGpu);
                results.Add(new GpuDto(gpu.Get()));
            }

            return results;
        }

        /// <summary>
        /// Builds a GPU info DTO from a native GPU pointer.
        /// </summary>
        /// <param name="gpu">Native GPU pointer.</param>
        /// <returns>GPU info record.</returns>
        /// <exception cref="ArgumentNullException">If <paramref name="gpu"/> is null.</exception>
        /// <exception cref="ObjectDisposedException">If the helper has been disposed.</exception>
        internal GpuDto GetGpuDto(IADLXGPU* gpu)
        {
            ThrowIfDisposed();
            if (gpu == null) throw new ArgumentNullException(nameof(gpu));
            return new GpuDto(gpu);
        }

        /// <summary>
        /// Enumerates native GPU interfaces. Caller must dispose the returned list/entries.
        /// </summary>
        /// <returns>Native GPU list pointer.</returns>
        /// <exception cref="ADLXException">If enumeration is unsupported or fails.</exception>
        /// <exception cref="ObjectDisposedException">If the helper has been disposed.</exception>
        internal IADLXGPUList* EnumerateGPUsNative()
        {
            ThrowIfDisposed();
            using (ADLXSync.EnterRead())
            {
            IADLXGPUList* pGpuList = null;
            var result = _system->GetGPUs(&pGpuList);
            if (result == ADLX_RESULT.ADLX_NOT_SUPPORTED || pGpuList == null)
                throw new ADLXException(ADLX_RESULT.ADLX_NOT_SUPPORTED, "GPU enumeration not supported by this ADLX system");
            if (result != ADLX_RESULT.ADLX_OK)
                throw new ADLXException(result, "Failed to enumerate GPUs");

            return pGpuList; // caller must wrap/dispose
            }
        }

        /// <summary>
        /// Disposes cached COM pointers and releases references.
        /// </summary>
        public void Dispose()
        {
            if (_disposed) return;
            _gpuAppsListChangedHandling?.Dispose();
            _gpusChangedHandling?.Dispose();
            _multimediaServices?.Dispose();
            _powerTuningServices?.Dispose();
            _performanceMonitoringServices?.Dispose();
            _gpuTuningServices?.Dispose();
            _threeDSettingsServices?.Dispose();
            _desktopServices?.Dispose();
            _displayServices?.Dispose();
            _system3?.Dispose();
            _system2?.Dispose();
            _system1?.Dispose();
            _disposed = true;
            GC.SuppressFinalize(this);
        }

        private void ThrowIfDisposed()
        {
            if (_disposed)
            {
                throw new ObjectDisposedException(nameof(ADLXSystemServicesHelper));
            }
        }

        ~ADLXSystemServicesHelper()
        {
            if (!_disposed)
            {
                Dispose();
            }
        }

        private IADLXDisplayServices* EnsureDisplayServices()
        {
            // Always reacquire to avoid stale pointers (e.g., display hotplug/driver reload).
            _displayServices?.Dispose();
            IADLXDisplayServices* services = null;
            var result = _system->GetDisplaysServices(&services);
            if (result == ADLX_RESULT.ADLX_NOT_SUPPORTED || services == null)
                throw new ADLXException(ADLX_RESULT.ADLX_NOT_SUPPORTED, "Display services not supported by this ADLX system");
            if (result != ADLX_RESULT.ADLX_OK)
                throw new ADLXException(result, "Failed to get display services");

            _displayServices = new ComPtr<IADLXDisplayServices>(services);
            return services;
        }

        private IADLXDesktopServices* EnsureDesktopServices()
        {
            // Always reacquire to avoid stale pointers after topology changes.
            _desktopServices?.Dispose();
            IADLXDesktopServices* services = null;
            var result = _system->GetDesktopsServices(&services);
            if (result == ADLX_RESULT.ADLX_NOT_SUPPORTED || services == null)
                throw new ADLXException(ADLX_RESULT.ADLX_NOT_SUPPORTED, "Desktop services not supported by this ADLX system");
            if (result != ADLX_RESULT.ADLX_OK)
                throw new ADLXException(result, "Failed to get desktop services");

            _desktopServices = new ComPtr<IADLXDesktopServices>(services);
            return services;
        }

        private IADLX3DSettingsServices* Ensure3DSettingsServices()
        {
            _threeDSettingsServices?.Dispose();
            IADLX3DSettingsServices* services = null;
            var result = _system->Get3DSettingsServices(&services);
            if (result == ADLX_RESULT.ADLX_NOT_SUPPORTED || services == null)
                throw new ADLXException(ADLX_RESULT.ADLX_NOT_SUPPORTED, "3D settings services not supported by this ADLX system");
            if (result != ADLX_RESULT.ADLX_OK)
                throw new ADLXException(result, "Failed to get 3D settings services");

            _threeDSettingsServices = new ComPtr<IADLX3DSettingsServices>(services);
            return services;
        }

        private IADLXGPUTuningServices* EnsureGPUTuningServices()
        {
            _gpuTuningServices?.Dispose();
            IADLXGPUTuningServices* services = null;
            var result = _system->GetGPUTuningServices(&services);
            if (result == ADLX_RESULT.ADLX_NOT_SUPPORTED || services == null)
                throw new ADLXException(ADLX_RESULT.ADLX_NOT_SUPPORTED, "GPU tuning services not supported by this ADLX system");
            if (result != ADLX_RESULT.ADLX_OK)
                throw new ADLXException(result, "Failed to get GPU tuning services");

            _gpuTuningServices = new ComPtr<IADLXGPUTuningServices>(services);
            return services;
        }

        private IADLXPerformanceMonitoringServices* EnsurePerformanceMonitoringServices()
        {
            _performanceMonitoringServices?.Dispose();
            IADLXPerformanceMonitoringServices* services = null;
            var result = _system->GetPerformanceMonitoringServices(&services);
            if (result == ADLX_RESULT.ADLX_NOT_SUPPORTED || services == null)
                throw new ADLXException(ADLX_RESULT.ADLX_NOT_SUPPORTED, "Performance monitoring services not supported by this ADLX system");
            if (result != ADLX_RESULT.ADLX_OK)
                throw new ADLXException(result, "Failed to get performance monitoring services");

            _performanceMonitoringServices = new ComPtr<IADLXPerformanceMonitoringServices>(services);
            return services;
        }

        private IADLXPowerTuningServices* EnsurePowerTuningServices()
        {
            _powerTuningServices?.Dispose();
            IADLXPowerTuningServices* services = null;
            ADLX_RESULT result;

            if (TryGetSystem2(out var system2))
            {
                result = system2->GetPowerTuningServices(&services);
            }
            else
            {
                var system1 = GetSystem1();
                result = system1->GetPowerTuningServices(&services);
            }

            if (result == ADLX_RESULT.ADLX_NOT_SUPPORTED || services == null)
                throw new ADLXException(ADLX_RESULT.ADLX_NOT_SUPPORTED, "Power tuning services not supported by this ADLX system");
            if (result != ADLX_RESULT.ADLX_OK)
                throw new ADLXException(result, "Failed to get power tuning services");

            _powerTuningServices = new ComPtr<IADLXPowerTuningServices>(services);
            return services;
        }

        private IADLXMultimediaServices* EnsureMultimediaServices()
        {
            _multimediaServices?.Dispose();
            var system2 = GetSystem2();
            IADLXMultimediaServices* services = null;
            var result = system2->GetMultimediaServices(&services);
            if (result == ADLX_RESULT.ADLX_NOT_SUPPORTED || services == null)
                throw new ADLXException(ADLX_RESULT.ADLX_NOT_SUPPORTED, "Multimedia services not supported by this ADLX system");
            if (result != ADLX_RESULT.ADLX_OK)
                throw new ADLXException(result, "Failed to get multimedia services");

            _multimediaServices = new ComPtr<IADLXMultimediaServices>(services);
            return services;
        }

        private IADLXGPUsChangedHandling* EnsureGPUsChangedHandling()
        {
            _gpusChangedHandling?.Dispose();
            IADLXGPUsChangedHandling* handling = null;
            var result = _system->GetGPUsChangedHandling(&handling);
            if (result == ADLX_RESULT.ADLX_NOT_SUPPORTED || handling == null)
                throw new ADLXException(ADLX_RESULT.ADLX_NOT_SUPPORTED, "GPU change handling not supported by this ADLX system");
            if (result != ADLX_RESULT.ADLX_OK)
                throw new ADLXException(result, "Failed to get GPU change handling");

            _gpusChangedHandling = new ComPtr<IADLXGPUsChangedHandling>(handling);
            return handling;
        }

        private IADLXGPUAppsListChangedHandling* EnsureGPUAppsListChangedHandling()
        {
            _gpuAppsListChangedHandling?.Dispose();
            var system2 = GetSystem2();
            IADLXGPUAppsListChangedHandling* handling = null;
            var result = system2->GetGPUAppsListChangedHandling(&handling);
            if (result == ADLX_RESULT.ADLX_NOT_SUPPORTED || handling == null)
                throw new ADLXException(ADLX_RESULT.ADLX_NOT_SUPPORTED, "GPU applications list handling not supported by this ADLX system");
            if (result != ADLX_RESULT.ADLX_OK)
                throw new ADLXException(result, "Failed to get GPU applications list handling");

            _gpuAppsListChangedHandling = new ComPtr<IADLXGPUAppsListChangedHandling>(handling);
            return handling;
        }

        private IADLXSystem1* GetSystem1()
        {
            if (_system1.HasValue)
                return _system1.Value.Get();

            if (!ADLXUtils.TryQueryInterface((IntPtr)_system, nameof(IADLXSystem1), out var pSystem1))
                throw new ADLXException(ADLX_RESULT.ADLX_NOT_SUPPORTED, "IADLXSystem1 is not supported by this ADLX system");

            _system1 = new ComPtr<IADLXSystem1>((IADLXSystem1*)pSystem1);
            return _system1.Value.Get();
        }

        private bool TryGetSystem1(out IADLXSystem1* system1)
        {
            if (_system1.HasValue)
            {
                system1 = _system1.Value.Get();
                return system1 != null;
            }

            if (ADLXUtils.TryQueryInterface((IntPtr)_system, nameof(IADLXSystem1), out var pSystem1))
            {
                _system1 = new ComPtr<IADLXSystem1>((IADLXSystem1*)pSystem1);
                system1 = _system1.Value.Get();
                return true;
            }

            system1 = null;
            return false;
        }

        private IADLXSystem2* GetSystem2()
        {
            if (_system2.HasValue)
                return _system2.Value.Get();

            if (!ADLXUtils.TryQueryInterface((IntPtr)_system, nameof(IADLXSystem2), out var pSystem2))
                throw new ADLXException(ADLX_RESULT.ADLX_NOT_SUPPORTED, "Extended system services not supported by this ADLX system");

            _system2 = new ComPtr<IADLXSystem2>((IADLXSystem2*)pSystem2);
            return _system2.Value.Get();
        }

        private bool TryGetSystem2(out IADLXSystem2* system2)
        {
            if (_system2.HasValue)
            {
                system2 = _system2.Value.Get();
                return system2 != null;
            }

            if (ADLXUtils.TryQueryInterface((IntPtr)_system, nameof(IADLXSystem2), out var pSystem2))
            {
                _system2 = new ComPtr<IADLXSystem2>((IADLXSystem2*)pSystem2);
                system2 = _system2.Value.Get();
                return true;
            }

            system2 = null;
            return false;
        }

        private IADLXSystem3* GetSystem3()
        {
            if (_system3.HasValue)
                return _system3.Value.Get();

            if (!ADLXUtils.TryQueryInterface((IntPtr)_system, nameof(IADLXSystem3), out var pSystem3))
                throw new ADLXException(ADLX_RESULT.ADLX_NOT_SUPPORTED, "IADLXSystem3 is not supported by this ADLX system");

            _system3 = new ComPtr<IADLXSystem3>((IADLXSystem3*)pSystem3);
            return _system3.Value.Get();
        }

        private bool TryGetSystem3(out IADLXSystem3* system3)
        {
            if (_system3.HasValue)
            {
                system3 = _system3.Value.Get();
                return system3 != null;
            }

            if (ADLXUtils.TryQueryInterface((IntPtr)_system, nameof(IADLXSystem3), out var pSystem3))
            {
                _system3 = new ComPtr<IADLXSystem3>((IADLXSystem3*)pSystem3);
                system3 = _system3.Value.Get();
                return true;
            }

            system3 = null;
            return false;
        }
    }

    #region GPU DTO
    public readonly struct GpuDto
    {
        public string Name { get; init; }
        public string VendorId { get; init; }
        public int UniqueId { get; init; }
        public uint TotalVRAM { get; init; }
        public string VRAMType { get; init; }
        public bool IsExternal { get; init; }
        public bool HasDesktops { get; init; }
        public string DeviceId { get; init; }
        public string PNPString { get; init; }
        public string DriverPath { get; init; }
        public ADLX_GPU_TYPE GPUType { get; init; }
        public ADLX_ASIC_FAMILY_TYPE AsicFamilyType { get; init; }
        public ADLX_PCI_BUS_TYPE PciBusType { get; init; }
        public uint PciBusLaneWidth { get; init; }
        public ADLX_MGPU_MODE MultiGpuMode { get; init; }
        public string ProductName { get; init; }
        public string SubSystemId { get; init; }
        public string SubSystemVendorId { get; init; }
        public string RevisionId { get; init; }
        public string DriverVersion { get; init; }
        public string AMDSoftwareVersion { get; init; }
        public string AMDWindowsDriverVersion { get; init; }
        public string AMDSoftwareEdition { get; init; }
        public uint AMDSoftwareReleaseYear { get; init; }
        public uint AMDSoftwareReleaseMonth { get; init; }
        public uint AMDSoftwareReleaseDay { get; init; }
        public LuidDto Luid { get; init; }

        [JsonConstructor]
        public GpuDto(string name, string vendorId, int uniqueId, uint totalVRAM, string vramType, bool isExternal, bool hasDesktops, string deviceId, string pnpString, string driverPath, ADLX_GPU_TYPE gpuType = ADLX_GPU_TYPE.GPUTYPE_UNDEFINED, ADLX_ASIC_FAMILY_TYPE asicFamilyType = ADLX_ASIC_FAMILY_TYPE.ASIC_UNDEFINED, ADLX_PCI_BUS_TYPE pciBusType = ADLX_PCI_BUS_TYPE.UNDEFINED, uint pciBusLaneWidth = 0, ADLX_MGPU_MODE multiGpuMode = ADLX_MGPU_MODE.MGPU_NONE, string productName = "", string subSystemId = "", string subSystemVendorId = "", string revisionId = "", string driverVersion = "", string amdSoftwareVersion = "", string amdWindowsDriverVersion = "", LuidDto? luid = null, string amdSoftwareEdition = "", uint amdSoftwareReleaseYear = 0, uint amdSoftwareReleaseMonth = 0, uint amdSoftwareReleaseDay = 0)
        {
            Name = name;
            VendorId = vendorId;
            UniqueId = uniqueId;
            TotalVRAM = totalVRAM;
            VRAMType = vramType;
            IsExternal = isExternal;
            HasDesktops = hasDesktops;
            DeviceId = deviceId;
            PNPString = pnpString;
            DriverPath = driverPath;
            GPUType = gpuType;
            AsicFamilyType = asicFamilyType;
            PciBusType = pciBusType;
            PciBusLaneWidth = pciBusLaneWidth;
            MultiGpuMode = multiGpuMode;
            ProductName = productName;
            SubSystemId = subSystemId;
            SubSystemVendorId = subSystemVendorId;
            RevisionId = revisionId;
            DriverVersion = driverVersion;
            AMDSoftwareVersion = amdSoftwareVersion;
            AMDWindowsDriverVersion = amdWindowsDriverVersion;
            Luid = luid ?? default;
            AMDSoftwareEdition = amdSoftwareEdition;
            AMDSoftwareReleaseYear = amdSoftwareReleaseYear;
            AMDSoftwareReleaseMonth = amdSoftwareReleaseMonth;
            AMDSoftwareReleaseDay = amdSoftwareReleaseDay;
        }

        internal unsafe GpuDto(IADLXGPU* pGpu)
        {
            static void EnsureSuccess(ADLX_RESULT result, string message)
            {
                if (result != ADLX_RESULT.ADLX_OK)
                    throw new ADLXException(result, message);
            }

            sbyte* namePtr = null;
            EnsureSuccess(pGpu->Name(&namePtr), "Failed to query GPU name");
            Name = ADLXUtils.MarshalString(&namePtr);

            sbyte* vendorIdPtr = null;
            EnsureSuccess(pGpu->VendorId(&vendorIdPtr), "Failed to query GPU vendor id");
            VendorId = ADLXUtils.MarshalString(&vendorIdPtr);

            int uid = 0;
            EnsureSuccess(pGpu->UniqueId(&uid), "Failed to query GPU unique id");
            UniqueId = uid;

            uint vram = 0;
            EnsureSuccess(pGpu->TotalVRAM(&vram), "Failed to query GPU VRAM total");
            TotalVRAM = vram;

            sbyte* vramTypePtr = null;
            EnsureSuccess(pGpu->VRAMType(&vramTypePtr), "Failed to query GPU VRAM type");
            VRAMType = ADLXUtils.MarshalString(&vramTypePtr);

            bool isExt = false;
            EnsureSuccess(pGpu->IsExternal(&isExt), "Failed to query GPU external flag");
            IsExternal = isExt;

            bool hasDesk = false;
            EnsureSuccess(pGpu->HasDesktops(&hasDesk), "Failed to query GPU desktop ownership flag");
            HasDesktops = hasDesk;

            sbyte* devIdPtr = null;
            EnsureSuccess(pGpu->DeviceId(&devIdPtr), "Failed to query GPU device id");
            DeviceId = ADLXUtils.MarshalString(&devIdPtr);

            sbyte* pnpPtr = null;
            EnsureSuccess(pGpu->PNPString(&pnpPtr), "Failed to query GPU PNP string");
            PNPString = ADLXUtils.MarshalString(&pnpPtr);

            sbyte* driverPathPtr = null;
            EnsureSuccess(pGpu->DriverPath(&driverPathPtr), "Failed to query GPU driver path");
            DriverPath = ADLXUtils.MarshalString(&driverPathPtr);

            // Optional identity details that may require newer interfaces; fall back to defaults when unsupported.
            var gpuType = ADLX_GPU_TYPE.GPUTYPE_UNDEFINED;
            var asicFamilyType = ADLX_ASIC_FAMILY_TYPE.ASIC_UNDEFINED;
            var pciBusType = ADLX_PCI_BUS_TYPE.UNDEFINED;
            uint pciBusLaneWidth = 0;
            var multiGpuMode = ADLX_MGPU_MODE.MGPU_NONE;
            var productName = string.Empty;
            var subSystemId = string.Empty;
            var subSystemVendorId = string.Empty;
            var revisionId = string.Empty;
            var driverVersion = string.Empty;
            var amdSoftwareVersion = string.Empty;
            var amdWindowsDriverVersion = string.Empty;
            var amdSoftwareEdition = string.Empty;
            uint amdSoftwareReleaseYear = 0;
            uint amdSoftwareReleaseMonth = 0;
            uint amdSoftwareReleaseDay = 0;
            var luid = default(ADLX_LUID);

            if (ADLXUtils.TryQueryInterface((IntPtr)pGpu, nameof(IADLXGPU1), out var pGpu1))
            {
                var gpu1 = (IADLXGPU1*)pGpu1;
                try
                {
                    _ = gpu1->Type(&gpuType);
                    _ = gpu1->ASICFamilyType(&asicFamilyType);
                    _ = gpu1->PCIBusType(&pciBusType);
                    _ = gpu1->PCIBusLaneWidth(&pciBusLaneWidth);
                    _ = gpu1->MultiGPUMode(&multiGpuMode);

                    sbyte* productPtr = null;
                    if (gpu1->ProductName(&productPtr) == ADLX_RESULT.ADLX_OK)
                        productName = ADLXUtils.MarshalString(&productPtr);

                    sbyte* subIdPtr = null;
                    if (gpu1->SubSystemId(&subIdPtr) == ADLX_RESULT.ADLX_OK)
                        subSystemId = ADLXUtils.MarshalString(&subIdPtr);

                    sbyte* subVendorPtr = null;
                    if (gpu1->SubSystemVendorId(&subVendorPtr) == ADLX_RESULT.ADLX_OK)
                        subSystemVendorId = ADLXUtils.MarshalString(&subVendorPtr);

                    sbyte* revisionPtr = null;
                    if (gpu1->RevisionId(&revisionPtr) == ADLX_RESULT.ADLX_OK)
                        revisionId = ADLXUtils.MarshalString(&revisionPtr);
                }
                finally
                {
                    ADLXUtils.ReleaseInterface((IntPtr)gpu1);
                }
            }

            if (ADLXUtils.TryQueryInterface((IntPtr)pGpu, nameof(IADLXGPU2), out var pGpu2))
            {
                var gpu2 = (IADLXGPU2*)pGpu2;
                try
                {
                    sbyte* drvPtr = null;
                    if (gpu2->DriverVersion(&drvPtr) == ADLX_RESULT.ADLX_OK)
                        driverVersion = ADLXUtils.MarshalString(&drvPtr);

                    sbyte* swPtr = null;
                    if (gpu2->AMDSoftwareVersion(&swPtr) == ADLX_RESULT.ADLX_OK)
                        amdSoftwareVersion = ADLXUtils.MarshalString(&swPtr);

                    sbyte* winPtr = null;
                    if (gpu2->AMDWindowsDriverVersion(&winPtr) == ADLX_RESULT.ADLX_OK)
                        amdWindowsDriverVersion = ADLXUtils.MarshalString(&winPtr);

                    sbyte* edPtr = null;
                    if (gpu2->AMDSoftwareEdition(&edPtr) == ADLX_RESULT.ADLX_OK)
                        amdSoftwareEdition = ADLXUtils.MarshalString(&edPtr);

                    uint year = 0, month = 0, day = 0;
                    if (gpu2->AMDSoftwareReleaseDate(&year, &month, &day) == ADLX_RESULT.ADLX_OK)
                    {
                        amdSoftwareReleaseYear = year;
                        amdSoftwareReleaseMonth = month;
                        amdSoftwareReleaseDay = day;
                    }

                    gpu2->LUID(&luid);
                }
                finally
                {
                    ADLXUtils.ReleaseInterface((IntPtr)gpu2);
                }
            }

            GPUType = gpuType;
            AsicFamilyType = asicFamilyType;
            PciBusType = pciBusType;
            PciBusLaneWidth = pciBusLaneWidth;
            MultiGpuMode = multiGpuMode;
            ProductName = productName;
            SubSystemId = subSystemId;
            SubSystemVendorId = subSystemVendorId;
            RevisionId = revisionId;
            DriverVersion = driverVersion;
            AMDSoftwareVersion = amdSoftwareVersion;
            AMDWindowsDriverVersion = amdWindowsDriverVersion;
            AMDSoftwareEdition = amdSoftwareEdition;
            AMDSoftwareReleaseYear = amdSoftwareReleaseYear;
            AMDSoftwareReleaseMonth = amdSoftwareReleaseMonth;
            AMDSoftwareReleaseDay = amdSoftwareReleaseDay;
            Luid = LuidDto.FromNative(luid);
        }
    }
    #endregion
}

