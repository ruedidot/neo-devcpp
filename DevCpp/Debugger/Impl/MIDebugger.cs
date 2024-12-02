using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Configuration;
using System.Text;
using System.Threading.Tasks;

namespace DevCpp.Debugger.Impl
{
    class MIDebugger
    {
        private GDBDebugger mDebugger;

        enum MIDebuggerStateEnum
        {
            Disconnected,
            Connected,
            TargetSpecified,
            Running,
            Stopped
        }

        MIDebuggerStateEnum mState;

        MIDebugger()
        {
            mDebugger = new GDBDebugger();
            mState = MIDebuggerStateEnum.Disconnected;
        }

        bool Connect()
        {
            if (mState == MIDebuggerStateEnum.Disconnected)
            {
                //h = mi_connect_local();
                //if (h != NULL)
                //{
                //    mState = MIDebuggerStateEnum.Connected;
                //    return true;
                //}
            }
            return false;
        }

        bool Disconnect()
        {
            if (mState == MIDebuggerStateEnum.Connected)
            {
                //gmi_gdb_exit(h);
                //mi_disconnect(h);
                mState = MIDebuggerStateEnum.Disconnected;
                return true;
            }
            return false;
        }

        int Run()
        {
            if (mState != MIDebuggerStateEnum.TargetSpecified)
            {
                return 0;
            }

            int res;
            //if (preRun)
            //    res = gmi_exec_continue(h);
            //else
            //    res = gmi_exec_run(h);
            //if (res)
            //    mState = MIDebuggerStateEnum.Running;

            return 0;// res;
        }

        bool Stop()
        {
            if (mState != MIDebuggerStateEnum.Running)
                return false;
            return false;// gmi_exec_interrupt(h);
        }

        bool Continue()
        {
            if (mState != MIDebuggerStateEnum.Stopped)
                return false;
            bool res = false;// gmi_exec_continue(h);
            if (res)
                mState = MIDebuggerStateEnum.Running;
            return res;
        }

        bool RunOrContinue()
        {
            //if (mState == MIDebuggerStateEnum.TargetSpecified)
            //    return Run();
            return Continue();
        }
    }
}
