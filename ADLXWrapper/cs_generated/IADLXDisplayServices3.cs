using System.Runtime.CompilerServices;

namespace ADLXWrapper;

/// <include file='IADLXDisplayServices3.xml' path='doc/member[@name="IADLXDisplayServices3"]/*' />
[NativeTypeName("struct IADLXDisplayServices3 : adlx::IADLXDisplayServices2")]
public unsafe partial struct IADLXDisplayServices3
{
    public void** lpVtbl;

    /// <inheritdoc cref="IADLXInterface.Acquire" />
    [return: NativeTypeName("adlx_long")]
    public int Acquire()
    {
        return ((delegate* unmanaged[Stdcall]<IADLXDisplayServices3*, int>)(lpVtbl[0]))((IADLXDisplayServices3*)Unsafe.AsPointer(ref this));
    }

    /// <inheritdoc cref="IADLXInterface.Release" />
    [return: NativeTypeName("adlx_long")]
    public int Release()
    {
        return ((delegate* unmanaged[Stdcall]<IADLXDisplayServices3*, int>)(lpVtbl[1]))((IADLXDisplayServices3*)Unsafe.AsPointer(ref this));
    }

    /// <inheritdoc cref="IADLXInterface.QueryInterface" />
    public ADLX_RESULT QueryInterface([NativeTypeName("const wchar_t *")] ushort* interfaceId, void** ppInterface)
    {
        return ((delegate* unmanaged[Stdcall]<IADLXDisplayServices3*, ushort*, void**, ADLX_RESULT>)(lpVtbl[2]))((IADLXDisplayServices3*)Unsafe.AsPointer(ref this), interfaceId, ppInterface);
    }

    /// <inheritdoc cref="IADLXDisplayServices.GetNumberOfDisplays" />
    public ADLX_RESULT GetNumberOfDisplays([NativeTypeName("adlx_uint *")] uint* numDisplays)
    {
        return ((delegate* unmanaged[Stdcall]<IADLXDisplayServices3*, uint*, ADLX_RESULT>)(lpVtbl[3]))((IADLXDisplayServices3*)Unsafe.AsPointer(ref this), numDisplays);
    }

    /// <inheritdoc cref="IADLXDisplayServices.GetDisplays" />
    public ADLX_RESULT GetDisplays([NativeTypeName("adlx::IADLXDisplayList **")] IADLXDisplayList** ppDisplay)
    {
        return ((delegate* unmanaged[Stdcall]<IADLXDisplayServices3*, IADLXDisplayList**, ADLX_RESULT>)(lpVtbl[4]))((IADLXDisplayServices3*)Unsafe.AsPointer(ref this), ppDisplay);
    }

    /// <inheritdoc cref="IADLXDisplayServices.Get3DLUT" />
    public ADLX_RESULT Get3DLUT([NativeTypeName("adlx::IADLXDisplay *")] IADLXDisplay* pDisplay, [NativeTypeName("adlx::IADLXDisplay3DLUT **")] IADLXDisplay3DLUT** ppDisp3DLUT)
    {
        return ((delegate* unmanaged[Stdcall]<IADLXDisplayServices3*, IADLXDisplay*, IADLXDisplay3DLUT**, ADLX_RESULT>)(lpVtbl[5]))((IADLXDisplayServices3*)Unsafe.AsPointer(ref this), pDisplay, ppDisp3DLUT);
    }

    /// <inheritdoc cref="IADLXDisplayServices.GetGamut" />
    public ADLX_RESULT GetGamut([NativeTypeName("adlx::IADLXDisplay *")] IADLXDisplay* pDisplay, [NativeTypeName("adlx::IADLXDisplayGamut **")] IADLXDisplayGamut** ppDispGamut)
    {
        return ((delegate* unmanaged[Stdcall]<IADLXDisplayServices3*, IADLXDisplay*, IADLXDisplayGamut**, ADLX_RESULT>)(lpVtbl[6]))((IADLXDisplayServices3*)Unsafe.AsPointer(ref this), pDisplay, ppDispGamut);
    }

    /// <inheritdoc cref="IADLXDisplayServices.GetGamma" />
    public ADLX_RESULT GetGamma([NativeTypeName("adlx::IADLXDisplay *")] IADLXDisplay* pDisplay, [NativeTypeName("adlx::IADLXDisplayGamma **")] IADLXDisplayGamma** ppDispGamma)
    {
        return ((delegate* unmanaged[Stdcall]<IADLXDisplayServices3*, IADLXDisplay*, IADLXDisplayGamma**, ADLX_RESULT>)(lpVtbl[7]))((IADLXDisplayServices3*)Unsafe.AsPointer(ref this), pDisplay, ppDispGamma);
    }

    /// <inheritdoc cref="IADLXDisplayServices.GetDisplayChangedHandling" />
    public ADLX_RESULT GetDisplayChangedHandling([NativeTypeName("adlx::IADLXDisplayChangedHandling **")] IADLXDisplayChangedHandling** ppDisplayChangedHandling)
    {
        return ((delegate* unmanaged[Stdcall]<IADLXDisplayServices3*, IADLXDisplayChangedHandling**, ADLX_RESULT>)(lpVtbl[8]))((IADLXDisplayServices3*)Unsafe.AsPointer(ref this), ppDisplayChangedHandling);
    }

    /// <inheritdoc cref="IADLXDisplayServices.GetFreeSync" />
    public ADLX_RESULT GetFreeSync([NativeTypeName("adlx::IADLXDisplay *")] IADLXDisplay* pDisplay, [NativeTypeName("adlx::IADLXDisplayFreeSync **")] IADLXDisplayFreeSync** ppFreeSync)
    {
        return ((delegate* unmanaged[Stdcall]<IADLXDisplayServices3*, IADLXDisplay*, IADLXDisplayFreeSync**, ADLX_RESULT>)(lpVtbl[9]))((IADLXDisplayServices3*)Unsafe.AsPointer(ref this), pDisplay, ppFreeSync);
    }

    /// <inheritdoc cref="IADLXDisplayServices.GetVirtualSuperResolution" />
    public ADLX_RESULT GetVirtualSuperResolution([NativeTypeName("adlx::IADLXDisplay *")] IADLXDisplay* pDisplay, [NativeTypeName("adlx::IADLXDisplayVSR **")] IADLXDisplayVSR** ppVSR)
    {
        return ((delegate* unmanaged[Stdcall]<IADLXDisplayServices3*, IADLXDisplay*, IADLXDisplayVSR**, ADLX_RESULT>)(lpVtbl[10]))((IADLXDisplayServices3*)Unsafe.AsPointer(ref this), pDisplay, ppVSR);
    }

    /// <inheritdoc cref="IADLXDisplayServices.GetGPUScaling" />
    public ADLX_RESULT GetGPUScaling([NativeTypeName("adlx::IADLXDisplay *")] IADLXDisplay* pDisplay, [NativeTypeName("adlx::IADLXDisplayGPUScaling **")] IADLXDisplayGPUScaling** ppGPUScaling)
    {
        return ((delegate* unmanaged[Stdcall]<IADLXDisplayServices3*, IADLXDisplay*, IADLXDisplayGPUScaling**, ADLX_RESULT>)(lpVtbl[11]))((IADLXDisplayServices3*)Unsafe.AsPointer(ref this), pDisplay, ppGPUScaling);
    }

    /// <inheritdoc cref="IADLXDisplayServices.GetScalingMode" />
    public ADLX_RESULT GetScalingMode([NativeTypeName("adlx::IADLXDisplay *")] IADLXDisplay* pDisplay, [NativeTypeName("adlx::IADLXDisplayScalingMode **")] IADLXDisplayScalingMode** ppScalingMode)
    {
        return ((delegate* unmanaged[Stdcall]<IADLXDisplayServices3*, IADLXDisplay*, IADLXDisplayScalingMode**, ADLX_RESULT>)(lpVtbl[12]))((IADLXDisplayServices3*)Unsafe.AsPointer(ref this), pDisplay, ppScalingMode);
    }

    /// <inheritdoc cref="IADLXDisplayServices.GetIntegerScaling" />
    public ADLX_RESULT GetIntegerScaling([NativeTypeName("adlx::IADLXDisplay *")] IADLXDisplay* pDisplay, [NativeTypeName("adlx::IADLXDisplayIntegerScaling **")] IADLXDisplayIntegerScaling** ppIntegerScaling)
    {
        return ((delegate* unmanaged[Stdcall]<IADLXDisplayServices3*, IADLXDisplay*, IADLXDisplayIntegerScaling**, ADLX_RESULT>)(lpVtbl[13]))((IADLXDisplayServices3*)Unsafe.AsPointer(ref this), pDisplay, ppIntegerScaling);
    }

    /// <inheritdoc cref="IADLXDisplayServices.GetColorDepth" />
    public ADLX_RESULT GetColorDepth([NativeTypeName("adlx::IADLXDisplay *")] IADLXDisplay* pDisplay, [NativeTypeName("adlx::IADLXDisplayColorDepth **")] IADLXDisplayColorDepth** ppColorDepth)
    {
        return ((delegate* unmanaged[Stdcall]<IADLXDisplayServices3*, IADLXDisplay*, IADLXDisplayColorDepth**, ADLX_RESULT>)(lpVtbl[14]))((IADLXDisplayServices3*)Unsafe.AsPointer(ref this), pDisplay, ppColorDepth);
    }

    /// <inheritdoc cref="IADLXDisplayServices.GetPixelFormat" />
    public ADLX_RESULT GetPixelFormat([NativeTypeName("adlx::IADLXDisplay *")] IADLXDisplay* pDisplay, [NativeTypeName("adlx::IADLXDisplayPixelFormat **")] IADLXDisplayPixelFormat** ppPixelFormat)
    {
        return ((delegate* unmanaged[Stdcall]<IADLXDisplayServices3*, IADLXDisplay*, IADLXDisplayPixelFormat**, ADLX_RESULT>)(lpVtbl[15]))((IADLXDisplayServices3*)Unsafe.AsPointer(ref this), pDisplay, ppPixelFormat);
    }

    /// <inheritdoc cref="IADLXDisplayServices.GetCustomColor" />
    public ADLX_RESULT GetCustomColor([NativeTypeName("adlx::IADLXDisplay *")] IADLXDisplay* pDisplay, [NativeTypeName("adlx::IADLXDisplayCustomColor **")] IADLXDisplayCustomColor** ppCustomColor)
    {
        return ((delegate* unmanaged[Stdcall]<IADLXDisplayServices3*, IADLXDisplay*, IADLXDisplayCustomColor**, ADLX_RESULT>)(lpVtbl[16]))((IADLXDisplayServices3*)Unsafe.AsPointer(ref this), pDisplay, ppCustomColor);
    }

    /// <inheritdoc cref="IADLXDisplayServices.GetHDCP" />
    public ADLX_RESULT GetHDCP([NativeTypeName("adlx::IADLXDisplay *")] IADLXDisplay* pDisplay, [NativeTypeName("adlx::IADLXDisplayHDCP **")] IADLXDisplayHDCP** ppHDCP)
    {
        return ((delegate* unmanaged[Stdcall]<IADLXDisplayServices3*, IADLXDisplay*, IADLXDisplayHDCP**, ADLX_RESULT>)(lpVtbl[17]))((IADLXDisplayServices3*)Unsafe.AsPointer(ref this), pDisplay, ppHDCP);
    }

    /// <inheritdoc cref="IADLXDisplayServices.GetCustomResolution" />
    public ADLX_RESULT GetCustomResolution([NativeTypeName("adlx::IADLXDisplay *")] IADLXDisplay* pDisplay, [NativeTypeName("adlx::IADLXDisplayCustomResolution **")] IADLXDisplayCustomResolution** ppCustomResolution)
    {
        return ((delegate* unmanaged[Stdcall]<IADLXDisplayServices3*, IADLXDisplay*, IADLXDisplayCustomResolution**, ADLX_RESULT>)(lpVtbl[18]))((IADLXDisplayServices3*)Unsafe.AsPointer(ref this), pDisplay, ppCustomResolution);
    }

    /// <inheritdoc cref="IADLXDisplayServices.GetVariBright" />
    public ADLX_RESULT GetVariBright([NativeTypeName("adlx::IADLXDisplay *")] IADLXDisplay* pDisplay, [NativeTypeName("adlx::IADLXDisplayVariBright **")] IADLXDisplayVariBright** ppVariBright)
    {
        return ((delegate* unmanaged[Stdcall]<IADLXDisplayServices3*, IADLXDisplay*, IADLXDisplayVariBright**, ADLX_RESULT>)(lpVtbl[19]))((IADLXDisplayServices3*)Unsafe.AsPointer(ref this), pDisplay, ppVariBright);
    }

    /// <inheritdoc cref="IADLXDisplayServices1.GetDisplayBlanking" />
    public ADLX_RESULT GetDisplayBlanking([NativeTypeName("adlx::IADLXDisplay *")] IADLXDisplay* pDisplay, [NativeTypeName("adlx::IADLXDisplayBlanking **")] IADLXDisplayBlanking** ppDisplayBlanking)
    {
        return ((delegate* unmanaged[Stdcall]<IADLXDisplayServices3*, IADLXDisplay*, IADLXDisplayBlanking**, ADLX_RESULT>)(lpVtbl[20]))((IADLXDisplayServices3*)Unsafe.AsPointer(ref this), pDisplay, ppDisplayBlanking);
    }

    /// <inheritdoc cref="IADLXDisplayServices2.GetDisplayConnectivityExperience" />
    public ADLX_RESULT GetDisplayConnectivityExperience([NativeTypeName("adlx::IADLXDisplay *")] IADLXDisplay* pDisplay, [NativeTypeName("adlx::IADLXDisplayConnectivityExperience **")] IADLXDisplayConnectivityExperience** ppDisplayConnectivityExperience)
    {
        return ((delegate* unmanaged[Stdcall]<IADLXDisplayServices3*, IADLXDisplay*, IADLXDisplayConnectivityExperience**, ADLX_RESULT>)(lpVtbl[21]))((IADLXDisplayServices3*)Unsafe.AsPointer(ref this), pDisplay, ppDisplayConnectivityExperience);
    }

    /// <include file='IADLXDisplayServices3.xml' path='doc/member[@name="IADLXDisplayServices3.GetDynamicRefreshRateControl"]/*' />
    public ADLX_RESULT GetDynamicRefreshRateControl([NativeTypeName("adlx::IADLXDisplay *")] IADLXDisplay* pDisplay, [NativeTypeName("adlx::IADLXDisplayDynamicRefreshRateControl **")] IADLXDisplayDynamicRefreshRateControl** ppDRRC)
    {
        return ((delegate* unmanaged[Stdcall]<IADLXDisplayServices3*, IADLXDisplay*, IADLXDisplayDynamicRefreshRateControl**, ADLX_RESULT>)(lpVtbl[22]))((IADLXDisplayServices3*)Unsafe.AsPointer(ref this), pDisplay, ppDRRC);
    }

    /// <include file='IADLXDisplayServices3.xml' path='doc/member[@name="IADLXDisplayServices3.GetFreeSyncColorAccuracy"]/*' />
    public ADLX_RESULT GetFreeSyncColorAccuracy([NativeTypeName("adlx::IADLXDisplay *")] IADLXDisplay* pDisplay, [NativeTypeName("adlx::IADLXDisplayFreeSyncColorAccuracy **")] IADLXDisplayFreeSyncColorAccuracy** ppFSCA)
    {
        return ((delegate* unmanaged[Stdcall]<IADLXDisplayServices3*, IADLXDisplay*, IADLXDisplayFreeSyncColorAccuracy**, ADLX_RESULT>)(lpVtbl[23]))((IADLXDisplayServices3*)Unsafe.AsPointer(ref this), pDisplay, ppFSCA);
    }
}
