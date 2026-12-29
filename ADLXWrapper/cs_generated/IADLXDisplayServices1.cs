using System.Runtime.CompilerServices;

namespace ADLXWrapper;

/// <include file='IADLXDisplayServices1.xml' path='doc/member[@name="IADLXDisplayServices1"]/*' />
[NativeTypeName("struct IADLXDisplayServices1 : adlx::IADLXDisplayServices")]
public unsafe partial struct IADLXDisplayServices1
{
    public void** lpVtbl;

    /// <inheritdoc cref="IADLXInterface.Acquire" />
    [return: NativeTypeName("adlx_long")]
    public int Acquire()
    {
        return ((delegate* unmanaged[Stdcall]<IADLXDisplayServices1*, int>)(lpVtbl[0]))((IADLXDisplayServices1*)Unsafe.AsPointer(ref this));
    }

    /// <inheritdoc cref="IADLXInterface.Release" />
    [return: NativeTypeName("adlx_long")]
    public int Release()
    {
        return ((delegate* unmanaged[Stdcall]<IADLXDisplayServices1*, int>)(lpVtbl[1]))((IADLXDisplayServices1*)Unsafe.AsPointer(ref this));
    }

    /// <inheritdoc cref="IADLXInterface.QueryInterface" />
    public ADLX_RESULT QueryInterface([NativeTypeName("const wchar_t *")] ushort* interfaceId, void** ppInterface)
    {
        return ((delegate* unmanaged[Stdcall]<IADLXDisplayServices1*, ushort*, void**, ADLX_RESULT>)(lpVtbl[2]))((IADLXDisplayServices1*)Unsafe.AsPointer(ref this), interfaceId, ppInterface);
    }

    /// <inheritdoc cref="IADLXDisplayServices.GetNumberOfDisplays" />
    public ADLX_RESULT GetNumberOfDisplays([NativeTypeName("adlx_uint *")] uint* numDisplays)
    {
        return ((delegate* unmanaged[Stdcall]<IADLXDisplayServices1*, uint*, ADLX_RESULT>)(lpVtbl[3]))((IADLXDisplayServices1*)Unsafe.AsPointer(ref this), numDisplays);
    }

    /// <inheritdoc cref="IADLXDisplayServices.GetDisplays" />
    public ADLX_RESULT GetDisplays([NativeTypeName("adlx::IADLXDisplayList **")] IADLXDisplayList** ppDisplay)
    {
        return ((delegate* unmanaged[Stdcall]<IADLXDisplayServices1*, IADLXDisplayList**, ADLX_RESULT>)(lpVtbl[4]))((IADLXDisplayServices1*)Unsafe.AsPointer(ref this), ppDisplay);
    }

    /// <inheritdoc cref="IADLXDisplayServices.Get3DLUT" />
    public ADLX_RESULT Get3DLUT([NativeTypeName("adlx::IADLXDisplay *")] IADLXDisplay* pDisplay, [NativeTypeName("adlx::IADLXDisplay3DLUT **")] IADLXDisplay3DLUT** ppDisp3DLUT)
    {
        return ((delegate* unmanaged[Stdcall]<IADLXDisplayServices1*, IADLXDisplay*, IADLXDisplay3DLUT**, ADLX_RESULT>)(lpVtbl[5]))((IADLXDisplayServices1*)Unsafe.AsPointer(ref this), pDisplay, ppDisp3DLUT);
    }

    /// <inheritdoc cref="IADLXDisplayServices.GetGamut" />
    public ADLX_RESULT GetGamut([NativeTypeName("adlx::IADLXDisplay *")] IADLXDisplay* pDisplay, [NativeTypeName("adlx::IADLXDisplayGamut **")] IADLXDisplayGamut** ppDispGamut)
    {
        return ((delegate* unmanaged[Stdcall]<IADLXDisplayServices1*, IADLXDisplay*, IADLXDisplayGamut**, ADLX_RESULT>)(lpVtbl[6]))((IADLXDisplayServices1*)Unsafe.AsPointer(ref this), pDisplay, ppDispGamut);
    }

    /// <inheritdoc cref="IADLXDisplayServices.GetGamma" />
    public ADLX_RESULT GetGamma([NativeTypeName("adlx::IADLXDisplay *")] IADLXDisplay* pDisplay, [NativeTypeName("adlx::IADLXDisplayGamma **")] IADLXDisplayGamma** ppDispGamma)
    {
        return ((delegate* unmanaged[Stdcall]<IADLXDisplayServices1*, IADLXDisplay*, IADLXDisplayGamma**, ADLX_RESULT>)(lpVtbl[7]))((IADLXDisplayServices1*)Unsafe.AsPointer(ref this), pDisplay, ppDispGamma);
    }

    /// <inheritdoc cref="IADLXDisplayServices.GetDisplayChangedHandling" />
    public ADLX_RESULT GetDisplayChangedHandling([NativeTypeName("adlx::IADLXDisplayChangedHandling **")] IADLXDisplayChangedHandling** ppDisplayChangedHandling)
    {
        return ((delegate* unmanaged[Stdcall]<IADLXDisplayServices1*, IADLXDisplayChangedHandling**, ADLX_RESULT>)(lpVtbl[8]))((IADLXDisplayServices1*)Unsafe.AsPointer(ref this), ppDisplayChangedHandling);
    }

    /// <inheritdoc cref="IADLXDisplayServices.GetFreeSync" />
    public ADLX_RESULT GetFreeSync([NativeTypeName("adlx::IADLXDisplay *")] IADLXDisplay* pDisplay, [NativeTypeName("adlx::IADLXDisplayFreeSync **")] IADLXDisplayFreeSync** ppFreeSync)
    {
        return ((delegate* unmanaged[Stdcall]<IADLXDisplayServices1*, IADLXDisplay*, IADLXDisplayFreeSync**, ADLX_RESULT>)(lpVtbl[9]))((IADLXDisplayServices1*)Unsafe.AsPointer(ref this), pDisplay, ppFreeSync);
    }

    /// <inheritdoc cref="IADLXDisplayServices.GetVirtualSuperResolution" />
    public ADLX_RESULT GetVirtualSuperResolution([NativeTypeName("adlx::IADLXDisplay *")] IADLXDisplay* pDisplay, [NativeTypeName("adlx::IADLXDisplayVSR **")] IADLXDisplayVSR** ppVSR)
    {
        return ((delegate* unmanaged[Stdcall]<IADLXDisplayServices1*, IADLXDisplay*, IADLXDisplayVSR**, ADLX_RESULT>)(lpVtbl[10]))((IADLXDisplayServices1*)Unsafe.AsPointer(ref this), pDisplay, ppVSR);
    }

    /// <inheritdoc cref="IADLXDisplayServices.GetGPUScaling" />
    public ADLX_RESULT GetGPUScaling([NativeTypeName("adlx::IADLXDisplay *")] IADLXDisplay* pDisplay, [NativeTypeName("adlx::IADLXDisplayGPUScaling **")] IADLXDisplayGPUScaling** ppGPUScaling)
    {
        return ((delegate* unmanaged[Stdcall]<IADLXDisplayServices1*, IADLXDisplay*, IADLXDisplayGPUScaling**, ADLX_RESULT>)(lpVtbl[11]))((IADLXDisplayServices1*)Unsafe.AsPointer(ref this), pDisplay, ppGPUScaling);
    }

    /// <inheritdoc cref="IADLXDisplayServices.GetScalingMode" />
    public ADLX_RESULT GetScalingMode([NativeTypeName("adlx::IADLXDisplay *")] IADLXDisplay* pDisplay, [NativeTypeName("adlx::IADLXDisplayScalingMode **")] IADLXDisplayScalingMode** ppScalingMode)
    {
        return ((delegate* unmanaged[Stdcall]<IADLXDisplayServices1*, IADLXDisplay*, IADLXDisplayScalingMode**, ADLX_RESULT>)(lpVtbl[12]))((IADLXDisplayServices1*)Unsafe.AsPointer(ref this), pDisplay, ppScalingMode);
    }

    /// <inheritdoc cref="IADLXDisplayServices.GetIntegerScaling" />
    public ADLX_RESULT GetIntegerScaling([NativeTypeName("adlx::IADLXDisplay *")] IADLXDisplay* pDisplay, [NativeTypeName("adlx::IADLXDisplayIntegerScaling **")] IADLXDisplayIntegerScaling** ppIntegerScaling)
    {
        return ((delegate* unmanaged[Stdcall]<IADLXDisplayServices1*, IADLXDisplay*, IADLXDisplayIntegerScaling**, ADLX_RESULT>)(lpVtbl[13]))((IADLXDisplayServices1*)Unsafe.AsPointer(ref this), pDisplay, ppIntegerScaling);
    }

    /// <inheritdoc cref="IADLXDisplayServices.GetColorDepth" />
    public ADLX_RESULT GetColorDepth([NativeTypeName("adlx::IADLXDisplay *")] IADLXDisplay* pDisplay, [NativeTypeName("adlx::IADLXDisplayColorDepth **")] IADLXDisplayColorDepth** ppColorDepth)
    {
        return ((delegate* unmanaged[Stdcall]<IADLXDisplayServices1*, IADLXDisplay*, IADLXDisplayColorDepth**, ADLX_RESULT>)(lpVtbl[14]))((IADLXDisplayServices1*)Unsafe.AsPointer(ref this), pDisplay, ppColorDepth);
    }

    /// <inheritdoc cref="IADLXDisplayServices.GetPixelFormat" />
    public ADLX_RESULT GetPixelFormat([NativeTypeName("adlx::IADLXDisplay *")] IADLXDisplay* pDisplay, [NativeTypeName("adlx::IADLXDisplayPixelFormat **")] IADLXDisplayPixelFormat** ppPixelFormat)
    {
        return ((delegate* unmanaged[Stdcall]<IADLXDisplayServices1*, IADLXDisplay*, IADLXDisplayPixelFormat**, ADLX_RESULT>)(lpVtbl[15]))((IADLXDisplayServices1*)Unsafe.AsPointer(ref this), pDisplay, ppPixelFormat);
    }

    /// <inheritdoc cref="IADLXDisplayServices.GetCustomColor" />
    public ADLX_RESULT GetCustomColor([NativeTypeName("adlx::IADLXDisplay *")] IADLXDisplay* pDisplay, [NativeTypeName("adlx::IADLXDisplayCustomColor **")] IADLXDisplayCustomColor** ppCustomColor)
    {
        return ((delegate* unmanaged[Stdcall]<IADLXDisplayServices1*, IADLXDisplay*, IADLXDisplayCustomColor**, ADLX_RESULT>)(lpVtbl[16]))((IADLXDisplayServices1*)Unsafe.AsPointer(ref this), pDisplay, ppCustomColor);
    }

    /// <inheritdoc cref="IADLXDisplayServices.GetHDCP" />
    public ADLX_RESULT GetHDCP([NativeTypeName("adlx::IADLXDisplay *")] IADLXDisplay* pDisplay, [NativeTypeName("adlx::IADLXDisplayHDCP **")] IADLXDisplayHDCP** ppHDCP)
    {
        return ((delegate* unmanaged[Stdcall]<IADLXDisplayServices1*, IADLXDisplay*, IADLXDisplayHDCP**, ADLX_RESULT>)(lpVtbl[17]))((IADLXDisplayServices1*)Unsafe.AsPointer(ref this), pDisplay, ppHDCP);
    }

    /// <inheritdoc cref="IADLXDisplayServices.GetCustomResolution" />
    public ADLX_RESULT GetCustomResolution([NativeTypeName("adlx::IADLXDisplay *")] IADLXDisplay* pDisplay, [NativeTypeName("adlx::IADLXDisplayCustomResolution **")] IADLXDisplayCustomResolution** ppCustomResolution)
    {
        return ((delegate* unmanaged[Stdcall]<IADLXDisplayServices1*, IADLXDisplay*, IADLXDisplayCustomResolution**, ADLX_RESULT>)(lpVtbl[18]))((IADLXDisplayServices1*)Unsafe.AsPointer(ref this), pDisplay, ppCustomResolution);
    }

    /// <inheritdoc cref="IADLXDisplayServices.GetVariBright" />
    public ADLX_RESULT GetVariBright([NativeTypeName("adlx::IADLXDisplay *")] IADLXDisplay* pDisplay, [NativeTypeName("adlx::IADLXDisplayVariBright **")] IADLXDisplayVariBright** ppVariBright)
    {
        return ((delegate* unmanaged[Stdcall]<IADLXDisplayServices1*, IADLXDisplay*, IADLXDisplayVariBright**, ADLX_RESULT>)(lpVtbl[19]))((IADLXDisplayServices1*)Unsafe.AsPointer(ref this), pDisplay, ppVariBright);
    }

    /// <include file='IADLXDisplayServices1.xml' path='doc/member[@name="IADLXDisplayServices1.GetDisplayBlanking"]/*' />
    public ADLX_RESULT GetDisplayBlanking([NativeTypeName("adlx::IADLXDisplay *")] IADLXDisplay* pDisplay, [NativeTypeName("adlx::IADLXDisplayBlanking **")] IADLXDisplayBlanking** ppDisplayBlanking)
    {
        return ((delegate* unmanaged[Stdcall]<IADLXDisplayServices1*, IADLXDisplay*, IADLXDisplayBlanking**, ADLX_RESULT>)(lpVtbl[20]))((IADLXDisplayServices1*)Unsafe.AsPointer(ref this), pDisplay, ppDisplayBlanking);
    }
}
