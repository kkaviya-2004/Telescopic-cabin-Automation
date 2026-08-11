using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using IntelliCAD.ApplicationServices;
using Teigha.DatabaseServices;


namespace Optimacabinpanel
{
    public partial class Form1 : Form
    {
        // =====================================================
        // CONSTRUCTOR & FORM LEVEL EVENTS
        // =====================================================
        public Form1()
        {
            InitializeComponent();

            this.KeyPreview = true;
            this.KeyDown += Form1_KeyDown;         
            BindCheckBoxToTextBox(Offset,Enteroffset);
         
            // Panel Details defaults
            panel2.Text = "300";
            panel4.Text = "300";
            rearpaneldim.Text = "560";
            // Disable all panel textboxes initially
            panel2.Enabled = false;
            panel3.Enabled = false;
            panel4.Enabled = false;
            rearpaneldim.Enabled = false;
            txtdepth.Leave += UpdatePanel3Default;
            panel2.Leave += UpdatePanel3Default;
            panel4.Leave += UpdatePanel3Default;
            Enteroffset.Enabled = false;
            Handrailpitch.Enabled = false;
        }
        private void UpdatePanel3Default(object sender, EventArgs e)
        {
            if (!Change.Checked)
            {
                if (double.TryParse(txtdepth.Text, out double depth) &&
                    double.TryParse(panel2.Text, out double p2) &&
                    double.TryParse(panel4.Text, out double p4))

                {
                    panel3.Text = (depth - (p2 + p4)).ToString();
                }
            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if ((e.KeyCode == Keys.Enter && !e.Shift)|| (e.KeyCode == Keys.Tab && !e.Shift))
            {
                SendKeys.SendWait("{TAB}");
                e.SuppressKeyPress = true;
            }
            
        }

        // =====================================================
        // GENERIC HELPERS
        // =====================================================
        private void BindCheckBoxToTextBox(CheckBox chk, TextBox txt)
        {
            chk.CheckedChanged += (s, e) => txt.Enabled = chk.Checked;
        }

        // =====================================================
        // WIDTH VALIDATION
        // =====================================================
        private void txtwidth_Leave(object sender, EventArgs e)
        {
            if (!double.TryParse(txtwidth.Text, out double carwidth))
            {
                MessageBox.Show("Enter a valid car width!");
                txtwidth.Focus();
                return;
            }

            if (carwidth <=950)
            {
                MessageBox.Show("Reached minimum car width limit!",
                    "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);

               
            }        

            if (carwidth > 1350)
            {
                MessageBox.Show("Reached maximum car width limit!.This is not apply for 6 Passenger.",
                    "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtwidth.Focus();
            }
        }

        // =====================================================
        // DEPTH VALIDATION
        // =====================================================
        private void txtdepth_Leave(object sender, EventArgs e)
        {
            if (!double.TryParse(txtdepth.Text, out double cardepth))
            {
                MessageBox.Show("Enter a valid car depth!");
                txtdepth.Focus();
                return;
            }

            if (cardepth < 750)
            {
                MessageBox.Show("Reached minimum car depth limit!",
                    "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
               
            }
           

            if (cardepth > 1400)
            {
                MessageBox.Show("Reached maximum car depth limit!.",
                    "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
              
            }
           
        }
        

        private void leftcenterpanel_Leave(object sender, EventArgs e)
        {
            if (double.TryParse(panel3.Text, out double val) && val < 100)
            {
                
                MessageBox.Show("Left Center Panel size should not be less than 100",
                    "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                panel3.Focus();
            }
        }

        private void leftthirdpanel_Leave(object sender, EventArgs e)
        {
            if (double.TryParse(panel4.Text, out double val) && val < 100)
            {
                MessageBox.Show("Left Third Panel size should not be less than 100",
                    "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                panel4.Focus();
            }
        } 

        // =====================================================
        // MAIN DESIGN BUTTON
        // =====================================================
        
        private void btn_Click(object sender, EventArgs e)
        {
            try
            {
                double carwidth = Convert.ToDouble(txtwidth.Text);
                double cardepth = Convert.ToDouble(txtdepth.Text);
                double carheight = Convert.ToDouble(txtheight.Text);
                double caropeningsize = Convert.ToDouble(caropensize.Text);
                double.TryParse(panel2.Text, out double Panel2);
                double.TryParse(panel3.Text, out double Panel3);
                double.TryParse(panel4.Text, out double Panel4);
                double.TryParse(rearpaneldim.Text, out double Rearcenterpanel);
                // Validate Handrail only if checkbox is checked
                double HandrailPitch = 0;
                bool showHandrail = false;

                if (Handrail.Checked && Handrailpitch.SelectedIndex != -1)
                {
                    HandrailPitch = Convert.ToDouble(Handrailpitch.SelectedItem);
                    showHandrail = true;
                }

                int Passengers = Convert.ToInt32(passengers.SelectedItem.ToString());
                string ButtonType = Touch.Checked ? "Touch" : (Button.Checked ? "Normal" : "");                          
                string Lightvisibility = lightvisibility.SelectedItem?.ToString();               
                string Carframetype = carframetype.SelectedItem?.ToString();
                string Cabintoptype = Cabintop_type.SelectedItem?.ToString();
                string Falseceilingtype = falseceiling_type.SelectedItem?.ToString();
                string CarFloorType = carfloortype.SelectedItem?.ToString();             
                string visValue = Touch.Checked ? "Touch" : btnvisibility.SelectedItem?.ToString();
                if (!Touch.Checked && string.IsNullOrEmpty(visValue))
                {
                    MessageBox.Show("Please select no of floors");
                    return;
                }
                if (
                  
                    string.IsNullOrEmpty(Lightvisibility) ||
                    string.IsNullOrEmpty(Carframetype) ||
                    string.IsNullOrEmpty(Falseceilingtype) ||
                    string.IsNullOrEmpty(CarFloorType)||
                    string.IsNullOrEmpty(Cabintoptype)
                    )
                {
                    MessageBox.Show("Please select all required options");
                    return;
                }

                double Offsetdim=0;

               
                if(Offset.Checked)
                {
                    double.TryParse(Enteroffset.Text, out Offsetdim);
                    Enteroffset.Enabled = true;
                }
                else
                {
                    Enteroffset.Enabled = false;
                }

                    Class1.Update(cardepth, carheight, carwidth, caropeningsize,
                                  visValue, Lightvisibility, Passengers,
                                  Carframetype, Falseceilingtype, CarFloorType, HandrailPitch, Cabintoptype, showHandrail, Offsetdim, ButtonType,Panel2,Panel3,Panel4, Rearcenterpanel);



                Class1.InsertOptiProjectDetails(
                    job_no.Text,
                    customername.Text,
                    Designby.SelectedItem.ToString(),
                    Checkedby.SelectedItem.ToString()
                );

                Class1.WriteSimpleTexts(
                    Lighttype.SelectedItem.ToString(),
                    job_no.Text,
                    customername.Text
                );

                if (string.IsNullOrWhiteSpace(txtFolderPath.Text))
                {
                    MessageBox.Show("Please select an output folder first.");
                    return;
                }

              
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // =====================================================
        // EXPLODED DRAWING BUTTON
        // =====================================================
        private void button1_Click(object sender, EventArgs e)
        {
            var dm = IntelliCAD.ApplicationServices.Application.DocumentManager;
            Document originalDoc = dm.MdiActiveDocument;

            // 🔹 File name
            string fileName = $"{job_no.Text} {customername.Text} OPTIMA RTO ({txtwidth.Text}x{txtdepth.Text}).dwg";

            // 🔹 Folder name
            string folderName = Path.GetFileNameWithoutExtension(fileName);

            // 🔹 Remove invalid characters
            foreach (char c in Path.GetInvalidFileNameChars())
            {
                folderName = folderName.Replace(c.ToString(), "");
            }

            // 🔹 Create final folder
            string newFolderPath = Path.Combine(txtFolderPath.Text, folderName);
            if (!Directory.Exists(newFolderPath))
            {
                Directory.CreateDirectory(newFolderPath);
            }

            // 🔹 TEMP path (outside folder)
            string tempFilePath = Path.Combine(Path.GetTempPath(), fileName);

            // 🔹 FINAL path (inside folder)
            string finalFilePath = Path.Combine(newFolderPath, fileName);

            try
            {
                // 🔴 Disable BAK
                IntelliCAD.ApplicationServices.Application.SetSystemVariable("ISAVEBAK", 0);

                // Clean temp if exists
                if (File.Exists(tempFilePath))
                {
                    File.SetAttributes(tempFilePath, FileAttributes.Normal);
                    File.Delete(tempFilePath);
                }

                // 1️⃣ Save to TEMP location
                originalDoc.Database.SaveAs(tempFilePath, DwgVersion.Current);

                // 2️⃣ Open TEMP drawing
                Document explodedDoc = dm.Open(tempFilePath, false);
                dm.MdiActiveDocument = explodedDoc;

                using (explodedDoc.LockDocument())
                {
                    // 3️⃣ Explode
                    ExplodeDynamicBlocksInModelSpace();

                    // 4️⃣ Clean lines
                    RemoveExplodeLines();

                    // 5️⃣ Save again (TEMP)
                    explodedDoc.Database.SaveAs(tempFilePath, DwgVersion.Current);       
                }

                // 6️⃣ Close TEMP drawing
                explodedDoc.CloseAndDiscard();

                // 7️⃣ Restore original drawing
                dm.MdiActiveDocument = originalDoc;

                // 🔟 Move TEMP → FINAL (this is the key fix)
                if (File.Exists(finalFilePath))
                {
                    File.SetAttributes(finalFilePath, FileAttributes.Normal);
                    File.Delete(finalFilePath);
                }

                File.Move(tempFilePath, finalFilePath);

                // ✅ Set ReadOnly
                File.SetAttributes(finalFilePath, FileAttributes.ReadOnly);

                // Delete BAK if any
                string bakFile = tempFilePath + ".bak";
                if (File.Exists(bakFile))
                {
                    File.SetAttributes(bakFile, FileAttributes.Normal);
                    File.Delete(bakFile);
                }

                MessageBox.Show("Exploded drawing created successfully.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Explode failed:\n" + ex.Message);
            }
        }

        // =====================================================
        // FILE & CAD HELPERS
        // =====================================================
        public static void RemoveExplodeLines()
        {
            Document doc = IntelliCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;

            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
                BlockTableRecord ms = (BlockTableRecord)tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);

                // Collect all entities on layer "explode line"
                List<ObjectId> toErase = new List<ObjectId>();
                foreach (ObjectId id in ms)
                {
                    Entity ent = tr.GetObject(id, OpenMode.ForRead) as Entity;
                    if (ent != null && ent.Layer == "explode line")
                    {
                        toErase.Add(id);
                    }
                }

                // Erase them
                foreach (ObjectId id in toErase)
                {
                    Entity ent = tr.GetObject(id, OpenMode.ForWrite) as Entity;
                    ent?.Erase();

                }


                tr.Commit();
            }
           
            doc.Editor.Regen();
            
        }
        public static void ExplodeDynamicBlocksInModelSpace()
        {
            Document doc = IntelliCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;

            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);

                BlockTableRecord ms = (BlockTableRecord)tr.GetObject(
                    bt[BlockTableRecord.ModelSpace],
                    OpenMode.ForWrite
                );

                // 1️⃣ Collect dynamic block references first
                List<ObjectId> dynamicBlocks = new List<ObjectId>();

                foreach (ObjectId id in ms)
                {
                    if (!id.ObjectClass.IsDerivedFrom(
                        Teigha.Runtime.RXObject.GetClass(typeof(BlockReference))))
                        continue;

                    BlockReference br = tr.GetObject(id, OpenMode.ForRead) as BlockReference;
                    if (br != null)
                    {
                        dynamicBlocks.Add(id);
                    }
                }

                // 2️⃣ Explode each dynamic block reference
                foreach (ObjectId brId in dynamicBlocks)
                {
                    BlockReference br = tr.GetObject(brId, OpenMode.ForWrite) as BlockReference;
                    if (br == null || br.IsErased) continue;

                    DBObjectCollection exploded = new DBObjectCollection();
                    br.Explode(exploded);

                    foreach (Entity ent in exploded)
                    {
                        // 🚫 DO NOT ADD ATTRIBUTE TEXT CREATED BY EXPLODE
                        if (ent is AttributeDefinition)
                            continue;

                        if (ent is AttributeReference)
                            continue;

                        ms.AppendEntity(ent);
                        tr.AddNewlyCreatedDBObject(ent, true);
                    }

                    // 3️⃣ Remove only the block reference
                    br.Erase();
                }

                tr.Commit();
            }

            doc.Editor.Regen();

           
        }
       

        // =====================================================
        // BROWSE BUTTON
        // =====================================================
        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog folderDialog = new FolderBrowserDialog())
            {
                folderDialog.Description = "Select output folder";
                folderDialog.ShowNewFolderButton = true;

                if (folderDialog.ShowDialog() == DialogResult.OK)
                {
                    txtFolderPath.Text = folderDialog.SelectedPath;
                }
            }
        }

       

        private void Handrail_CheckedChanged(object sender, EventArgs e)
        {
            Handrailpitch.Enabled= Handrail.Checked;
            if (!Handrail.Checked)
            {
                Handrailpitch.SelectedIndex = -1; // clear selection
            }
        }

        private void Touch_CheckedChanged(object sender, EventArgs e)
        {
            // Disable NoofFloors when Touchbutton is selected
            btnvisibility.Enabled = !Touch.Checked;
            if (Touch.Checked)
            {
                btnvisibility.SelectedIndex = -1;
            }
        }

        private void Change_CheckedChanged(object sender, EventArgs e)
        {
            bool editable = Change.Checked;

            panel2.Enabled = editable;
            panel3.Enabled = editable;
            panel4.Enabled = editable;
            rearpaneldim.Enabled = editable;

            
        }
    }
    
}
