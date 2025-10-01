using System;
using System.Runtime.InteropServices;
using System.Text;

namespace Utilities
{
    public class ZKC3_100
    {
        #region Dll Import Functions

        [DllImport("plcommpro.dll", EntryPoint = "Connect")]
        public static extern IntPtr Connect(string Parameters);
        [DllImport("plcommpro.dll", EntryPoint = "Disconnect")]
        public static extern IntPtr Disconnect(IntPtr hConnectionResult);
        [DllImport("plcommpro.dll", EntryPoint = "PullLastError")]
        public static extern int PullLastError();
        [DllImport("plcommpro.dll", EntryPoint = "ControlDevice")]
        public static extern int ControlDevice(IntPtr hConnectionResult, int operationid, int param1, int param2, int param3, int param4, string options);
        [DllImport("plcommpro.dll", EntryPoint = "GetRTLog")]
        public static extern int GetRTLog(IntPtr h, ref byte buffer, int buffersize);
        [DllImport("plcommpro.dll", EntryPoint = "GetDeviceData")]
        public static extern int GetDeviceData(IntPtr h, ref byte buffer, int buffersize, string tablename, string filename, string filter, string options);

        #endregion

        #region Members

        IntPtr h = IntPtr.Zero;
        public class EventData
        {
            public string strTime = string.Empty, strPin = string.Empty, strCardNo = string.Empty, strDoorID = string.Empty, strEventType = string.Empty,
                strInOutState = string.Empty, strVerifyMode = string.Empty;
        }
        public int LocationId { get; set; }
        public int LocationTypeId { get; set; }
        public bool IsConnected { get; set; }

        #endregion

        #region Public Methods

        public bool ConnectByTCP(string strIPAddress, int iPortNo, string strPassword)
        {
            try
            {
                string strConnectionString = string.Format("protocol=TCP,ipaddress={0},port={1},timeout=2000,passwd={2}", strIPAddress, iPortNo, strPassword);
                h = Connect(strConnectionString);
                if (h != IntPtr.Zero)
                    //{
                    //    int iErrorResult = PullLastError();
                    //    Helper.ShowMessage(string.Format("Error Connecting To C3-100 device Connection Error Code = {0}", iErrorResult));
                    //}    
                    //else
                    return true;
            }
            catch (Exception ex)
            {
                ErrorHandler.LogError(ex);
            }
            return false;
        }
        public void Disconnect()
        {
            try
            {
                Disconnect(h);
            }
            catch (Exception ex)
            {
                ErrorHandler.LogError(ex);
            }
        }
        public bool OpenDoor(int iDoorID)
        {
            try
            {
                if (h == IntPtr.Zero)
                    Helper.ShowMessage("Connect to control first.");
                else
                {
                    int iWaitSeconds = 1;
                    if (ControlC3Device(1, iDoorID, 1, iWaitSeconds, 0))
                        return true;
                    else
                    {
                        int iErrorResult = PullLastError();
                        Helper.ShowMessage(string.Format("Error Controling C3-100 device Operation ID = {0}; DoorID = {1}; Out Put Address = {2}; Door Sate = {3};"
                            + " Error Code = {1}", 1, iDoorID, 1, iWaitSeconds, iErrorResult));
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorHandler.LogError(ex);
            }
            return false;
        }
        public bool CloseDoor(int iDoorID)
        {
            try
            {
                if (h == IntPtr.Zero)
                    Helper.ShowMessage("Connect to control first.");
                else
                {
                    if (ControlC3Device(1, iDoorID, 1, 0, 0))
                        return true;
                    else
                    {
                        int iErrorResult = PullLastError();
                        Helper.ShowMessage(string.Format("Error Controling C3-100 device Operation ID = {0}; DoorID = {1}; Out Put Address = {2}; Door Sate = {3};"
                            + " Error Code = {1}", 1, iDoorID, 1, 0, iErrorResult));
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorHandler.LogError(ex);
            }
            return false;
        }
        public bool ControlC3Device(int iOperationID, int iParam1, int iParam2, int iParam3, int iParam4)
        {
            return ControlC3Device(iOperationID, iParam1, iParam2, iParam3, iParam4, string.Empty);
        }
        public bool ControlC3Device(int iOperationID, int iParam1, int iParam2, int iParam3, int iParam4, string strOptions)
        {
            try
            {
                int iControlResult = ControlDevice(h, iOperationID, iParam1, iParam2, iParam3, iParam4, strOptions);
                return iControlResult >= 0;
            }
            catch (Exception ex)
            {
                if (ex is AccessViolationException)
                    return false;
                ErrorHandler.LogError(ex);
            }
            return false;
        }
        public EventData ReadEventData()
        {
            try
            {
                EventData rdevntdtCurrentEvent = new EventData();
                byte[] buffer = new byte[256];
                int buffersize = 256;
                int iReadResult = GetRTLog(h, ref buffer[0], buffersize);
                if (iReadResult < 0)
                    //{
                    //Helper.ShowMessage("Device is not connected.");
                    return null;
                //}
                else
                {
                    string strReadResult = Encoding.Default.GetString(buffer);
                    string[] strReadResultData = strReadResult.Split(',');
                    if (strReadResultData.Length == 7)
                    {
                        rdevntdtCurrentEvent.strCardNo = strReadResultData[2];
                        if (Helper.CheckNumberInt(rdevntdtCurrentEvent.strCardNo))
                        {
                            long iCardNo = Convert.ToInt32(rdevntdtCurrentEvent.strCardNo);
                            if (iCardNo < 1)
                                return null;
                        }
                        rdevntdtCurrentEvent.strTime = strReadResultData[0];
                        rdevntdtCurrentEvent.strPin = strReadResultData[1];
                        rdevntdtCurrentEvent.strDoorID = strReadResultData[3];
                        rdevntdtCurrentEvent.strEventType = strReadResultData[4];
                        rdevntdtCurrentEvent.strInOutState = strReadResultData[5];
                        rdevntdtCurrentEvent.strVerifyMode = strReadResultData[6];
                        return rdevntdtCurrentEvent;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorHandler.LogError(ex);
            }
            return null;
        }
        public bool OpenAuxilaryDoor(int iAuxilaryDoorID, int iNoOfOpenSeconds)
        {
            try
            {
                return ControlC3Device(1, iAuxilaryDoorID, 2, iNoOfOpenSeconds, 1);
            }
            catch (Exception ex)
            {
                ErrorHandler.LogError(ex);
            }
            return false;
        }
        public EventData[] ReadAllNewEventData()
        {
            try
            {
                byte[] buffer = new byte[256];
                int buffersize = 256;
                int iReadResult = GetDeviceData(h, ref buffer[0], buffersize, "transaction", "*", "", "NewRecord");
                if (iReadResult < 0)
                {
                    Helper.ShowMessage("Device is not connected.");
                    return null;
                }
                else
                {
                    string strReadResult = Encoding.Default.GetString(buffer);
                    string[] strReadResultData = strReadResult.Split("\n".ToCharArray());
                    if (strReadResultData != null && strReadResultData.Length > 2)
                    {
                        EventData[] rdevntdtCurrentEvent = new EventData[strReadResultData.Length - 2];
                        for (int i = 0; i < rdevntdtCurrentEvent.Length; i++)
                        {
                            rdevntdtCurrentEvent[i] = new EventData();
                            string[] strReadResultSubData = strReadResultData[i + 1].Split(',');
                            if (strReadResultSubData.Length == 7)
                            {
                                rdevntdtCurrentEvent[i].strCardNo = strReadResultSubData[0];
                                if (Helper.CheckNumberInt(rdevntdtCurrentEvent[i].strCardNo))
                                {
                                    long iCardNo = Convert.ToInt64(rdevntdtCurrentEvent[i].strCardNo);
                                    if (iCardNo < 1)
                                        rdevntdtCurrentEvent[i] = null;
                                    else
                                    {
                                        rdevntdtCurrentEvent[i].strTime = strReadResultSubData[6];
                                        rdevntdtCurrentEvent[i].strDoorID = strReadResultSubData[3];
                                        rdevntdtCurrentEvent[i].strEventType = strReadResultSubData[4];
                                        rdevntdtCurrentEvent[i].strInOutState = strReadResultSubData[5];
                                        rdevntdtCurrentEvent[i].strVerifyMode = strReadResultSubData[2];
                                    }
                                }
                                else
                                    rdevntdtCurrentEvent[i] = null;
                            }
                        }
                        return rdevntdtCurrentEvent;
                    }
                    if (strReadResultData.Length == 7)
                    {
                        //rdevntdtCurrentEvent.strCardNo = strReadResultData[2];
                        //if (Helper.CheckNumberInt(rdevntdtCurrentEvent.strCardNo))
                        //{
                        //    int iCardNo = Convert.ToInt32(rdevntdtCurrentEvent.strCardNo);
                        //    if (iCardNo < 1)
                        //        return null;
                        //}
                        //rdevntdtCurrentEvent.strTime = strReadResultData[0];
                        //rdevntdtCurrentEvent.strPin = strReadResultData[1];
                        //rdevntdtCurrentEvent.strDoorID = strReadResultData[3];
                        //rdevntdtCurrentEvent.strEventType = strReadResultData[4];
                        //rdevntdtCurrentEvent.strInOutState = strReadResultData[5];
                        //rdevntdtCurrentEvent.strVerifyMode = strReadResultData[6];
                        ////return rdevntdtCurrentEvent;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorHandler.LogError(ex);
            }
            return null;
        }

        #endregion
    }
}
