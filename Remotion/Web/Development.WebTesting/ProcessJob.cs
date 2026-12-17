// SPDX-FileCopyrightText: (c) RUBICON IT GmbH, www.rubicon.eu
// SPDX-License-Identifier: LGPL-2.1-or-later
using System;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace Remotion.Web.Development.WebTesting;

public static class ProcessJob
{
  private static IntPtr _job;

  public static void AttachCurrentProcess ()
  {
    if (!OperatingSystem.IsWindows() || _job != IntPtr.Zero) return;
    _job = CreateJobObject(IntPtr.Zero, null);
    var info = new JOBOBJECT_EXTENDED_LIMIT_INFORMATION
               {
                   BasicLimitInformation = new JOBOBJECT_BASIC_LIMIT_INFORMATION { LimitFlags = 0x2000 } // KILL_ON_JOB_CLOSE
               };
    int len = Marshal.SizeOf(info);
    IntPtr ptr = Marshal.AllocHGlobal(len);
    Marshal.StructureToPtr(info, ptr, false);
    SetInformationJobObject(_job, 9 /*ExtendedLimitInformation*/, ptr, (uint)len);
    Marshal.FreeHGlobal(ptr);
    AssignProcessToJobObject(_job, Process.GetCurrentProcess().Handle);
  }

  [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
  static extern IntPtr CreateJobObject (IntPtr a, string? n);

  [DllImport("kernel32.dll")]
  static extern bool SetInformationJobObject (IntPtr j, int c, IntPtr i, uint l);

  [DllImport("kernel32.dll")]
  static extern bool AssignProcessToJobObject (IntPtr j, IntPtr p);

  [StructLayout(LayoutKind.Sequential)]
  struct JOBOBJECT_BASIC_LIMIT_INFORMATION
  {
    public long a, b;
    public uint LimitFlags;
    public UIntPtr c, d;
    public uint e;
    public UIntPtr f;
    public uint g, h;
  }

  [StructLayout(LayoutKind.Sequential)]
  struct IO_COUNTERS
  {
    public ulong a, b, c, d, e, f;
  }

  [StructLayout(LayoutKind.Sequential)]
  struct JOBOBJECT_EXTENDED_LIMIT_INFORMATION
  {
    public JOBOBJECT_BASIC_LIMIT_INFORMATION BasicLimitInformation;
    public IO_COUNTERS Io;
    public UIntPtr a, b, c, d;
  }
}
