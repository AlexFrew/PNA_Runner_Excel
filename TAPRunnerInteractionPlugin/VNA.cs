using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;
using OpenTap;

//Note this template assumes that you have a SCPI based instrument, and accordingly
//extends the ScpiInstrument base class.

//If you do NOT have a SCPI based instrument, you should modify this instance to extend
//the (less powerful) Instrument base class.

namespace TAPRunnerInteractionPlugin
{
    [Display("VNA", Group: "TAPRunnerInteractionPlugin", Description: "Sends SCPI to VNA")]
    public class VNA: ScpiInstrument
    {
        #region Settings
        // ToDo: Add property here for each parameter the end user should be able to change
        #endregion

        public VNA()
        {
            Name = "Keysight VNA Runner";
            // ToDo: Set default values for properties / settings.
        }

        /// <summary>
        /// Open procedure for the instrument.
        /// </summary>
        public override void Open()
        {

            base.Open();
            // TODO:  Open the connection to the instrument here

            //if (!IdnString.Contains("Instrument ID"))
            //{
            //    Log.Error("This instrument driver does not support the connected instrument.");
            //    throw new ArgumentException("Wrong instrument type.");
            // }

        }

        /// <summary>
        /// Close procedure for the instrument.
        /// </summary>
        public override void Close()
        {
            // TODO:  Shut down the connection to the instrument here.
            base.Close();   
        }

        internal void VNA_Reset()
        {
            ScpiCommand("*RST");
        }

        internal void Setup()
        {
            ScpiCommand("SYST:FPReset");

            ScpiCommand("FORM ASC");

            ScpiCommand("DISPlay:WINDow1:STATE ON");

            ScpiCommand("calc1:par:def S1P1,S11");

            ScpiCommand("disp:wind1:trace1:feed S1P1");

            ScpiCommand("calc1:par:def S2P1,S21");

            ScpiCommand("disp:wind1:trace2:feed S2P1");

            ScpiCommand("calc1:par:def S1P2,S12");

            ScpiCommand("disp:wind1:trace3:feed S1P2");

            ScpiCommand("calc1:par:def S2P2,S22");

            ScpiCommand("disp:wind1:trace4:feed S2P2");
        }

        internal void Start_Freq(string StringExample)
        {
            ScpiCommand("SENSe1:FREQuency:Star  " + StringExample);
        }

        internal string S11()
        {
            string Wave_S11;

            TapThread.Sleep(200);

            ScpiCommand("CALCulate1:PARameter:SELect 'S1P1'");

            Wave_S11 = ScpiQuery("calc1:data? fdata");



            return Wave_S11;
        }

        internal string S12()
        {
            string Wave_S12;

            //TapThread.Sleep(200);

            ScpiCommand("CALCulate1:PARameter:SELect 'S1P2'");

            Wave_S12 = ScpiQuery("calc1:data? fdata");



            return Wave_S12;
        }

        internal string S21()
        {
            string Wave_S21;

            //TapThread.Sleep(200);

            ScpiCommand("CALCulate1:PARameter:SELect 'S2P1'");

            Wave_S21 = ScpiQuery("calc1:data? fdata");

            return Wave_S21;
        }

        internal string S22()
        {
            string Wave_S22;

            //TapThread.Sleep(200);

            ScpiCommand("CALCulate1:PARameter:SELect 'S2P2'");

            Wave_S22 = ScpiQuery("calc1:data? fdata");

            return Wave_S22;
        }
    }
}
