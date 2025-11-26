using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;
using System.IO;
using OpenTap;
using Excel = Microsoft.Office.Interop.Excel;


namespace TAPRunnerInteractionPlugin
{    
    [Display("Excel", Group: "TAPRunnerInteractionPlugin", Description: "Insert a description here")]
    public class PNA_Excel: ResultListener
    {
        #region Settings
        Excel.Application oXL;
        Excel._Workbook oWB;
        Excel._Worksheet oSheet;
        Excel.Range oRng;
        #endregion
       

        public PNA_Excel()
        {
            Name = "PNA Runner Excel";
            // ToDo: Set default values for properties / settings.
        }

        public override void OnTestPlanRunStart(TestPlanRun planRun)
        {
            //Add handling code for test plan run start.
        }

        public override void OnTestStepRunStart(TestStepRun stepRun)
        {
            //Add handling code for test step run start.
        }

         public override void OnResultPublished(Guid stepRun, ResultTable result)
        {
            // Add handling code for result data.
            OnActivity();
        }

        public override void OnTestStepRunCompleted(TestStepRun stepRun)
        {
            //Add handling code for test step run completed.
        }

        public override void OnTestPlanRunCompleted(TestPlanRun planRun, Stream logStream)
        {
            //Add handling for test plan run completed.
        }

        public override void Open()
        {
            base.Open();

            oXL = new Excel.Application();
            oXL.Visible = true;

            //Get a new workbook.
            oWB = (Excel._Workbook)(oXL.Workbooks.Add(System.Reflection.Missing.Value));
            oSheet = (Excel._Worksheet)oWB.ActiveSheet;

            oSheet.Cells[1, 1] = "Keysight PNA Result Data";
            //Add resource open code.
        }

        public override void Close()
        {
            //Add resource close code.
            base.Close();
        }

        internal void Number(int result)
        {
            oSheet.Cells[2, 1] = "A + B Result";

            oSheet.Cells[2, 2] = result;
            oRng = oSheet.get_Range("A1", "A2");
            oRng.EntireColumn.AutoFit();

        }

        internal void S11(double[] wave_s11s)
        {
            int row = 4;

            int x = wave_s11s.Length;

            oSheet.Cells[4, 5] = "S11";

            for (int i = 0; i < x; i++)
            {
                row = row + 1;

                oSheet.Cells[row, 5] = wave_s11s[i];
            }
        }

        internal void S12(double[] wave_s12s)
        {
            int row = 4;

            int x = wave_s12s.Length;

            oSheet.Cells[4, 6] = "S12";

            for (int i = 0; i < x; i++)
            {
                row = row + 1;

                oSheet.Cells[row, 6] = wave_s12s[i];
            }
        }

        internal void S21(double[] wave_s21s)
        {
            int row = 4;

            int x = wave_s21s.Length;

            oSheet.Cells[4, 7] = "S21";

            for (int i = 0; i < x; i++)
            {
                row = row + 1;

                oSheet.Cells[row, 7] = wave_s21s[i];
            }
        }

        internal void S22(double[] wave_s22s)
        {
            int row = 4;

            int x = wave_s22s.Length;

            oSheet.Cells[4, 8] = "S22";

            for (int i = 0; i < x; i++)
            {
                row = row + 1;

                oSheet.Cells[row, 8] = wave_s22s[i];
            }

        }

        internal void Operator(string Operator)
        {
           
            oSheet.Cells[2, 3] = "Operator";
            oSheet.Cells[2, 4] = Operator;
        }
    }
}
