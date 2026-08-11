using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IntelliCAD.ApplicationServices;
using IntelliCAD.EditorInput;
using Teigha.DatabaseServices;
using Teigha.Geometry;
using IntelliCAD.Runtime;
using Teigha.Runtime;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Drawing;

namespace Optimacabinpanel
{
  
    public class Class1
    {

        public static void Update(double cardepth, double carheight, double carwidth, double caropeningsize, string visValue, string Lightvisibility,int Passengers,string Carframetype,string Falseceilingtype,string CarFloorType,double HandrailPitch,string Cabintoptype, bool showHandrail,double Offsetdim,string ButtonType,double Panel2,double Panel3,double Panel4,double Rearpanel)
        {
            Document doc = IntelliCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;
            Editor ed = doc.Editor;

            // PANEL SIZE CALCULATIONS
            // --------------------------------------

            // LEFT
            // 
            double Bending = 1.77;
            double front2;
            
                {                  
                    double left2centerhole = 0;
                    double semicantilever = 0;
                    double CabinbottomfrontArray = 0;
                    double CabinbottomsidetopArray = 0;
                    double CabinbottomsidedownArray = 0;
                    double CabinbottomArray = ((cardepth+90)-4)/2;
               
                    double left1 = Panel2 - Bending;
                    double left3 = Panel4 - Bending;
                    double left2 = Panel3 - Bending;
                    left2centerhole = left2 / 2;
                    semicantilever = 504;
                    CabinbottomsidetopArray = 260;
                    CabinbottomsidedownArray = 250;
                    CabinbottomfrontArray = (((carwidth+60)- 4)/2)+150;                     
                                      
                    // REAR panels (stretch values)
                    double rear2constant = Rearpanel;
                    double rear1 = (((carwidth - rear2constant) / 2) + 27.5) - Bending;           
                    double rear3 = rear1;                    
                    double rear2 = rear2constant - Bending;    
                    double rear2centerhole = (rear2constant - 100) / 2;                
                    //// RIGHT side panels
                    double right1 = left3;
                    double right2 = left2;
                    double right2centerhole = right2 / 2.0;
                    //Pelmet 
                    double pelmetdoorsize = (((caropeningsize / 2) + 25) - 10) - 1.71;
                    double pelmetdistance = caropeningsize;
                //front panels
                if (Offsetdim > 0)
                {
                    front2 = ((carwidth - caropeningsize) + Offsetdim + 27.5) - Bending;
                }

                else
                {

                    front2 = (((carwidth - caropeningsize)) + 27.5) - Bending;
                }
                    
                    double front2centerhole = (front2-68.23)/2;

                    ///Fceiling
                    double fceilingwidth = carwidth - 70;
                    double fceilingdepth = (cardepth - 80);
                    double center = rear2;
                    double centerLeft = center / 2.0;
                    double centerRight = center / 2.0;
                    double side = ((fceilingwidth - rear2constant) / 2.0) - Bending;                  
                    double fceilingsidedistance = side - 0.63;
                    double fceilingcenterlighthole = side / 2.0;
                    double SingleFalsceiling_array = fceilingdepth-100;
                    double Singlefspacing1 = (fceilingsidedistance - 78.2) / 2;
                   

                    //Cabinbottom
                    double Cabinbottomleft1 = (left1 - 100) + Bending;
                    double Cabinbottomleftcenter = (((left2 - 50)+ Bending) /2);
                    double Cabinbottomleft3 = (left3 - 100) + Bending;                  
                    double Cabinbottomrear1 = (rear1 - 100)+ Bending;
                    double Cabinbottomrearcenter = ((rear2 - 100) / 2)+0.885;
                    double Cabinbottomrear3 = (rear3-100)+ Bending;                                                  
                    double Cabinbottomfrontpanel = carwidth - caropeningsize;
                    double Cabinbottomfrontslot = front2-68.23;
                    //CabinTop
                    double Cabintoppelmetdistance3 = ((caropeningsize - 100) / 3)*3;
                    double Cabintoppelmetdistance1 = (caropeningsize - 100) / 3;
                    double Cabintoppelmetdistance2 = ((caropeningsize - 100) / 3)*2;
                    double Topinnerslot = (((carwidth - 70) -560) / 2) + 560;
                    /*if (Cabinbottomfrontpanel<=250)
                    {
                        front2 = Cabinbottomfrontpanel;
                    }*/
                    //HandrailPitch
                    double handrailcalculation1 =rear1-(((HandrailPitch - rear2constant)/2)-0.89);
                    double handrailcalculation2 = ((HandrailPitch - rear2constant) / 2) - 0.89;

                    //Cabindoubletop
                    double doubletopuparray = Cabinbottomleft3 + (Cabinbottomleftcenter - 25.9) + 75+70+3.46;
                    double doubletopdownarray = Cabinbottomleftcenter + Cabinbottomleft1 + 73.27 + 75 + 25.09+3.46;
                    double totalsingletopdepth = ((Cabinbottomleft1 * 2) + (Cabinbottomleftcenter * 2) + 3.8 + (75 * 3) + 78.4) / 2;

                    using (Transaction tr = db.TransactionManager.StartTransaction())
                    {
                        BlockTable bt = tr.GetObject(db.BlockTableId, OpenMode.ForRead) as BlockTable;


                        // --------------------------------------
                        // GET BLOCK DEFINITIONS
                        // --------------------------------------
                        ObjectId id_front1panelclientscope = bt["OPTIMATOCABINZEROPANEL1"];
                        ObjectId id_frontpanelPolyvinyl = bt["Optinewzeropanel1"];
                        ObjectId id_Offsetfrontpanelclientscope = bt["OffsetOpticlientscope"];
                        ObjectId id_OffsetfrontpanelPolyvinyl = bt["OffsetOptizeropanel"];
                        ObjectId id_left1 = bt["Opticabinpanel2"];   // left 1st
                        ObjectId id_left2 = bt["Opticabinpanel3"];   // left 2nd
                        ObjectId id_left3 = bt["Opticabinpanel4"];   // left 3rd
                        ObjectId id_rear1 = bt["Opticabinpanel5"];   // rear 1st
                        ObjectId id_rear2 = bt["Opticabinpanel6"];   // rear 2nd
                        ObjectId id_rear3 = bt["Opticabinpanel7"];   // rear 3rd
                        ObjectId id_right1 = bt["Opticabinpanel8"];
                        ObjectId id_right2 = bt["Opticabinpanel9"];
                        ObjectId id_Tright2 = bt["TOpticabinpanel9"];
                        ObjectId id_button1 = bt["Opticabinpanel10A"];
                        ObjectId id_button2 = bt["Opticabinpanel10B"];
                        ObjectId id_button3 = bt["Opticabinpanel10C"];
                        ObjectId id_button4 = bt["Opticabinpanel10D"];
                        ObjectId id_Tpanel10 = bt["TOptipanel10"];
                        ObjectId id_front2 = bt["Opticabinpanel14"];
                        ObjectId id_Pelmet = bt["Opticabinpanel12"];
                        ObjectId id_PolyvinylPelmet = bt["OptiPolyvinyPelmetl"];
                        ObjectId id_falseceiling = bt["OptitripleFalseceiling"];                     
                        ObjectId id_8passengercabinbottom = bt["8PassengerOpticabinbottom"];
                        ObjectId id_cabinSingletop = bt["OpticabinSingletop"];
                        ObjectId id_cabinDoubletop = bt["Opticabintop"];
                        ObjectId id_Singlefalseceiling = bt["Optisinglefalseceiling"];
                        ObjectId id_Optiouterbox = bt["Optiouterbox"];
                        ObjectId id_Optiouterbox1 = bt["Optiouterbox1"];
                        ObjectId id_Projectdetails = bt["OptiProjectdetails"];
                        ObjectId id_cabinbottom = bt["Opticabinbottom"];
                        ObjectId id_Tcabinbottom = bt["TOpticabinbottom"];
                        ObjectId id_Offsetcabinbottom = bt["OffsetOptibottom"];
                        ObjectId id_TcabinSingletop = bt["TOpticabinsingletop"];
                        ObjectId id_TOptidoubletop = bt["TOpticabindoubletop"];
                        ObjectId id_Offsetcabindoubletop = bt["OffsetOptidoubletop"];
                        ObjectId id_OffsetcabinSingletop = bt["OffsetOptiSingletop"];
                        ObjectId id_TOffsetOptibottom = bt["TOffsetOptibottom"];
                        ObjectId id_TOffsetOptisingletop = bt["TOffsetOptisingletop"];
                        ObjectId id_TOffsetOptidoubletop = bt["TOffsetOptidoubletop"];

                    BlockTableRecord ms =
                            tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite) as BlockTableRecord;
                    // --------------------------------------
                    //INSERT PELMET PANELS
                    // --------------------------------------
                    if (CarFloorType == "Clientscope")
                    {
                        BlockReference b_PELMET = new BlockReference(new Teigha.Geometry.Point3d(2500, 1950, 0), id_Pelmet);
                        ms.AppendEntity(b_PELMET); tr.AddNewlyCreatedDBObject(b_PELMET, true);
                        //Pelmet 
                        SetDyn(b_PELMET, "PelmetDistance1", pelmetdoorsize);
                        SetDyn(b_PELMET, "PelmetDistance2", pelmetdistance);
                        SetDyn(b_PELMET, "PelmetDistance4", Cabintoppelmetdistance1);
                        SetDyn(b_PELMET, "PelmetDistance5", Cabintoppelmetdistance1);
                    }
                    else
                    {
                        BlockReference b_PolyvinylPelmet=new BlockReference(new Teigha.Geometry.Point3d(2500, 1950, 0), id_PolyvinylPelmet);
                        ms.AppendEntity(b_PolyvinylPelmet); tr.AddNewlyCreatedDBObject(b_PolyvinylPelmet, true);
                        //Pelmet 
                        SetDyn(b_PolyvinylPelmet, "PelmetDistance1", pelmetdoorsize);
                        SetDyn(b_PolyvinylPelmet, "PelmetDistance2", pelmetdistance);
                        SetDyn(b_PolyvinylPelmet, "PelmetDistance4", Cabintoppelmetdistance1);
                        SetDyn(b_PolyvinylPelmet, "PelmetDistance5", Cabintoppelmetdistance1);
                    }

                        //project details column
                        BlockReference b_Optiouterbox = new BlockReference(new Teigha.Geometry.Point3d(2100, 5900, 0), id_Optiouterbox);
                        ms.AppendEntity(b_Optiouterbox); tr.AddNewlyCreatedDBObject(b_Optiouterbox, true);

                        BlockReference b_Optiouterbox1 = new BlockReference(new Teigha.Geometry.Point3d(-1000,448.64, 0), id_Optiouterbox1);
                        ms.AppendEntity(b_Optiouterbox1); tr.AddNewlyCreatedDBObject(b_Optiouterbox1, true);

                    //BlockReference b_Optiprojectdetails = new BlockReference(new Teigha.Geometry.Point3d(2000,8000,0), id_Projectdetails);
                    //ms.AppendEntity(b_Optiprojectdetails); tr.AddNewlyCreatedDBObject(b_Optiprojectdetails, true);
                 
                    // DYNAMIC PANEL PLACEMENT
                    // --------------------------------------
                    double gap = 200; // spacing between panels
                    double currentX = 2500;
                    double panelY = 5000;
                    if (CarFloorType == "Clientscope" && (Offsetdim==0))
                        {
                            BlockReference b_front1 = new BlockReference(new Teigha.Geometry.Point3d(currentX, panelY, 0), id_front1panelclientscope);
                            ms.AppendEntity(b_front1); tr.AddNewlyCreatedDBObject(b_front1, true);
                            currentX += 213.87 + gap;
                    }

                        else if(CarFloorType == "Polyvinyl"&&(Offsetdim==0))
                        {
                            BlockReference b_frontpanelPolyvinyl = new BlockReference(new Teigha.Geometry.Point3d(currentX, panelY, 0), id_frontpanelPolyvinyl);
                            ms.AppendEntity(b_frontpanelPolyvinyl); tr.AddNewlyCreatedDBObject(b_frontpanelPolyvinyl, true);
                            currentX += 213.87 + gap;

                    }
                    if (CarFloorType == "Clientscope"&&(Offsetdim>0))
                    {
                        BlockReference b_Offsetfrontpanelclientscope = new BlockReference(new Teigha.Geometry.Point3d(currentX, panelY, 0), id_Offsetfrontpanelclientscope);
                        ms.AppendEntity(b_Offsetfrontpanelclientscope); tr.AddNewlyCreatedDBObject(b_Offsetfrontpanelclientscope, true);
                        SetDyn(b_Offsetfrontpanelclientscope, "Offset", Offsetdim+27.5);
                        currentX += 283.87 + gap;
                    }
                    else if(CarFloorType == "Polyvinyl"&&(Offsetdim > 0))
                    {
                        BlockReference b_OffsetfrontpanelPolyvinyl = new BlockReference(new Teigha.Geometry.Point3d(currentX, panelY, 0), id_OffsetfrontpanelPolyvinyl);
                        ms.AppendEntity(b_OffsetfrontpanelPolyvinyl); tr.AddNewlyCreatedDBObject(b_OffsetfrontpanelPolyvinyl, true);
                        SetDyn(b_OffsetfrontpanelPolyvinyl, "Offset", Offsetdim+27.5);
                        currentX += 283.87 + gap;
                    }

                    // --------------------------------------
                    // INSERT LEFT SIDE PANELS
                    // --------------------------------------                                       
                     
                        BlockReference b_left1 = new BlockReference(new Teigha.Geometry.Point3d(currentX, panelY, 0), id_left1);
                        ms.AppendEntity(b_left1); tr.AddNewlyCreatedDBObject(b_left1, true);
                        SetDyn(b_left1, "depthpanel2", left1);
                        currentX = AdvanceX(b_left1, currentX, left1, gap);
                        BlockReference b_left2 = new BlockReference(new Teigha.Geometry.Point3d(currentX, panelY, 0), id_left2);
                        ms.AppendEntity(b_left2); tr.AddNewlyCreatedDBObject(b_left2, true);
                        SetDyn(b_left2, "depthpanel3", left2);
                        SetVisibility(b_left2, "SlotVisibility", left2, cardepth, Carframetype);
                        SetDyn(b_left2, "centerholepanel3", left2centerhole);
                        currentX = AdvanceX(b_left2, currentX, left2, gap);
                        BlockReference b_left3 = new BlockReference(new Teigha.Geometry.Point3d(currentX, panelY, 0), id_left3);
                        ms.AppendEntity(b_left3); tr.AddNewlyCreatedDBObject(b_left3, true);
                        SetDyn(b_left3, "depthpanel4", left3);
                        currentX = AdvanceX(b_left3, currentX, left3, gap);

                    // --------------------------------------
                    //insert REAR PANELS
                    // --------------------------------------
                    showHandrail = HandrailPitch > 0;
                    string visibilityState = showHandrail ? "Hpitch" : "No Hpitch";

                        BlockReference b_rear1 = new BlockReference(new Teigha.Geometry.Point3d(currentX, panelY, 0), id_rear1);
                        ms.AppendEntity(b_rear1); tr.AddNewlyCreatedDBObject(b_rear1, true);
                        SetDyn(b_rear1, "depthpanel5", rear1);
                        SetVisibility(b_rear1, visibilityState);                  
                        currentX = AdvanceX(b_rear1, currentX, rear1, gap);
                    if (showHandrail)
                    {
                        SetDyn(b_rear1, "Handrailpitch", handrailcalculation1);
                    }
                        BlockReference b_rear2 = new BlockReference(new Teigha.Geometry.Point3d(currentX, panelY, 0), id_rear2);
                        ms.AppendEntity(b_rear2); tr.AddNewlyCreatedDBObject(b_rear2, true);
                        SetDyn(b_rear2, "centerholepanel6", rear2centerhole);
                        SetDyn(b_rear2, "depthpanel6", rear2);
                        SetVisibility(b_rear2, "SlotVisibility", rear2, cardepth, Carframetype);
                        currentX = AdvanceX(b_rear2, currentX, rear2, gap);
                        BlockReference b_rear3 = new BlockReference(new Teigha.Geometry.Point3d(currentX, panelY, 0), id_rear3);
                        ms.AppendEntity(b_rear3); tr.AddNewlyCreatedDBObject(b_rear3, true);
                        SetDyn(b_rear3, "depthpanel7", rear3);
                        SetVisibility(b_rear3, visibilityState);
                        if (showHandrail)
                        {
                        
                        SetDyn(b_rear3, "Hpitch", handrailcalculation1);
                         }

                        currentX = AdvanceX(b_rear3, currentX, rear3, gap);

                    // --------------------------------------
                    // INSERT RIGHT SIDE PANELS (same blocks)
                    // --------------------------------------

                    BlockReference b_right1 = new BlockReference(new Teigha.Geometry.Point3d(currentX, panelY, 0), id_right1);
                    ms.AppendEntity(b_right1); tr.AddNewlyCreatedDBObject(b_right1, true);
                    // Right Side (same values)
                    SetDyn(b_right1, "depthpanel8", right1);
                    currentX = AdvanceX(b_right1, currentX, right1, gap);

                    if (ButtonType == "Normal")
                    {
                        BlockReference b_right2 = new BlockReference(new Teigha.Geometry.Point3d(currentX, panelY, 0), id_right2);
                        ms.AppendEntity(b_right2); tr.AddNewlyCreatedDBObject(b_right2, true);
                        SetDyn(b_right2, "depthpanel9", right2);
                        SetVisibility(b_right2, "SlotVisibility", right2, cardepth,Carframetype);
                        SetDyn(b_right2, "centerholepanel9", right2centerhole);
                        currentX += right2 + gap;
                    }
                    if(ButtonType=="Touch")
                    {
                        BlockReference b_Tright2 = new BlockReference(new Teigha.Geometry.Point3d(currentX, panelY, 0), id_Tright2);
                        ms.AppendEntity(b_Tright2); tr.AddNewlyCreatedDBObject(b_Tright2, true);
                        SetDyn(b_Tright2, "depthpanel9", right2);
                        SetVisibility(b_Tright2, "SlotVisibility", right2, cardepth, Carframetype);
                        SetDyn(b_Tright2, "centerholepanel9", right2centerhole);
                        currentX += right2 + gap;
                    }

                    // --------------------------------------
                    //INSERT BUTTON PANELS
                    // --------------------------------------
                    if (ButtonType == "Normal")
                    {
                        BlockReference b_button1 = new BlockReference(new Teigha.Geometry.Point3d(currentX, 3800, 0), id_button1);
                        ms.AppendEntity(b_button1); tr.AddNewlyCreatedDBObject(b_button1, true);
                        BlockReference b_button2 = new BlockReference(new Teigha.Geometry.Point3d(currentX, 5300, 0), id_button2);
                        ms.AppendEntity(b_button2); tr.AddNewlyCreatedDBObject(b_button2, true);
                        //visibilitybuttonpanel
                        SetVisibility(b_button2, "Visibility1", visValue);
                        currentX += 300 + gap;
                        BlockReference b_button3 = new BlockReference(new Teigha.Geometry.Point3d(currentX, panelY, 0), id_button3);
                        ms.AppendEntity(b_button3); tr.AddNewlyCreatedDBObject(b_button3, true);
                        currentX += 300 + gap;
                        BlockReference b_button4 = new BlockReference(new Teigha.Geometry.Point3d(currentX, panelY, 0), id_button4);
                        ms.AppendEntity(b_button4); tr.AddNewlyCreatedDBObject(b_button4, true);
                        currentX += 300 + gap;                      

                    }
                    if(ButtonType=="Touch")
                    {
                        BlockReference b_Tpanel10 = new BlockReference(new Teigha.Geometry.Point3d(currentX, panelY, 0), id_Tpanel10);
                        ms.AppendEntity(b_Tpanel10); tr.AddNewlyCreatedDBObject(b_Tpanel10, true);
                        SetDyn(b_Tpanel10, "depthpanel10", left1);
                        SetVisibility(b_Tpanel10, "SlotVisibility", left1, cardepth, Carframetype);
                        SetDyn(b_Tpanel10, "centerholepanel10", left1/2);
                        SetDyn(b_Tpanel10, "Cutout", left1/2);
                        currentX += left1+ gap;
                    }
                    // --------------------------------------
                    //INSERT FRONT PANELS
                    // --------------------------------------
                    if (ButtonType == "Normal")
                    {
                        BlockReference b_front2 = new BlockReference(new Teigha.Geometry.Point3d(currentX, panelY, 0), id_front2);
                        ms.AppendEntity(b_front2); tr.AddNewlyCreatedDBObject(b_front2, true);

                        // Front Side
                        SetDyn(b_front2, "depthpanel14", front2);
                        SetDyn(b_front2, "centerholepanel14", front2centerhole);

                        if (CarFloorType == "Clientscope")
                        {
                            SetDyn(b_front2, "Distance1", 175);

                        }
                        else if (CarFloorType == "Polyvinyl")
                        {
                            SetDyn(b_front2, "Distance1", 195);
                        }


                        SetVisibility(b_front2, "Visibility3", front2, cardepth, Carframetype);

                    }
                    else
                    {
                        BlockReference b_front2 = new BlockReference(new Teigha.Geometry.Point3d(currentX, panelY, 0), id_front2);
                        ms.AppendEntity(b_front2); tr.AddNewlyCreatedDBObject(b_front2, true);

                        // Front Side
                        SetDyn(b_front2, "depthpanel14", front2);
                        SetDyn(b_front2, "centerholepanel14", front2centerhole);

                        if (CarFloorType == "Clientscope")
                        {
                            SetDyn(b_front2, "Distance1", 175);

                        }
                        else if (CarFloorType == "Polyvinyl")
                        {
                            SetDyn(b_front2, "Distance1", 195);
                        }


                        SetVisibility(b_front2, "Visibility3", front2, cardepth, Carframetype);

                    }

                    int lightCount = int.Parse(Lightvisibility);
                        double Fceilinglightspacing1 = (fceilingdepth - 268.22);
                        //double Fceilinglightspacing2 = (fceilingdepth - 280);
                        double spacing1, spacing2, spacing3;
                    double baseValue = Math.Max(((carwidth - 70) - 1.77), fceilingdepth);

                    double Hole1 = (baseValue - 6) / 2;
                   
                    //--------------------------------------
                    //INSERT SINGLEFALSECEILING
                    //--------------------------------------
                    if (Falseceilingtype == "Single")
                        {
                            DeleteFalseCeiling("OptitripleFalseceiling");
                            BlockReference b_Singlefalseceiling = new BlockReference(new Teigha.Geometry.Point3d(3800, 2300, 0), id_Singlefalseceiling);
                            ms.AppendEntity(b_Singlefalseceiling); tr.AddNewlyCreatedDBObject(b_Singlefalseceiling, true);                                                                                                 
                            SetDyn(b_Singlefalseceiling, "FceilingDistance3", fceilingdepth);
                            SetDyn(b_Singlefalseceiling, "Fceilingrightlight", (((carwidth / 2) - 35) - 0.885)-235);
                            SetDyn(b_Singlefalseceiling, "Fceilingleftlight", (((carwidth / 2) - 35) - 0.885)-235);
                            SetDyn(b_Singlefalseceiling, "OffsetLeft", (((carwidth / 2) - 35) - 0.885));
                            SetDyn(b_Singlefalseceiling, "OffsetRight",(((carwidth / 2) - 35) - 0.885));
                            SetDyn(b_Singlefalseceiling, "SlotDistance1", ((((carwidth - (rear2constant + 70)) / 2) + rear2constant)) / 2);
                            SetDyn(b_Singlefalseceiling, "SlotDistance2", ((((carwidth - (rear2constant + 70)) / 2) + rear2constant)) / 2);
                            SetDyn(b_Singlefalseceiling, "hole1", Hole1);
                            SetDyn(b_Singlefalseceiling, "hole2", Hole1);

                            SetVisibility(b_Singlefalseceiling, "Visibility6", Lightvisibility);

                            if (lightCount == 3)
                            {
                                spacing1 = Fceilinglightspacing1 / (lightCount - 1);
                                SetVisibility(b_Singlefalseceiling, "Visibility6", "3Lights");
                                SetDyn(b_Singlefalseceiling, "Light2", spacing1);


                            }
                            else if (lightCount == 4)
                            {
                                spacing2 = Fceilinglightspacing1 / (lightCount - 1);
                                SetVisibility(b_Singlefalseceiling, "Visibility6", "4Lights");
                                SetDyn(b_Singlefalseceiling, "Light1", spacing2);
                                SetDyn(b_Singlefalseceiling, "Light2",spacing2 * 2);

                            }
                            else
                            {
                                spacing3 = Fceilinglightspacing1 / (lightCount - 1);
                                SetVisibility(b_Singlefalseceiling, "Visibility6", "5Lights");
                                SetDyn(b_Singlefalseceiling, "Light1", spacing3);
                                SetDyn(b_Singlefalseceiling, "Light2", spacing3 * 2);
                                SetDyn(b_Singlefalseceiling, "Light3", spacing3 * 3);
                            }

                        }
                        //--------------------------------------
                        //INSERT TRIPLEFALSECEILING
                        // --------------------------------------
                        else if (Falseceilingtype == "Triple")
                        {
                            DeleteFalseCeiling("Optisinglefalseceiling");
                            BlockReference b_Falseceiling = new BlockReference(new Teigha.Geometry.Point3d(3800, 2300, 0), id_falseceiling);
                            ms.AppendEntity(b_Falseceiling); tr.AddNewlyCreatedDBObject(b_Falseceiling, true);
                            SetDyn(b_Falseceiling, "FceilingDistance4", centerLeft);
                            SetDyn(b_Falseceiling, "FceilingDistance5", centerRight);
                            SetDyn(b_Falseceiling, "FLDistance2", side);
                            SetDyn(b_Falseceiling, "FLDistance1", side);
                            SetDyn(b_Falseceiling, "lhsiderhstretch", side);
                            SetDyn(b_Falseceiling, "RHSIDELEFTSTRETCH", side);
                            SetDyn(b_Falseceiling, "FceilingDistance3", fceilingdepth);
                            SetDyn(b_Falseceiling, "Fceilingrightlight", fceilingcenterlighthole);
                            SetDyn(b_Falseceiling, "Fceilingleftlight", fceilingcenterlighthole);
                            SetDyn(b_Falseceiling, "Fceilinglefthole", fceilingcenterlighthole);
                            SetDyn(b_Falseceiling, "Fceilingrighthole", fceilingcenterlighthole);
                            
                            SetDyn(b_Falseceiling, "Fceilingarray", SingleFalsceiling_array);
                            SetDyn(b_Falseceiling, "Fceilingtop2", (Singlefspacing1+20)-20);
                            SetDyn(b_Falseceiling, "Fceilingtop1", Singlefspacing1);
                            SetDyn(b_Falseceiling, "Fceilingtop3", Singlefspacing1);
                            SetDyn(b_Falseceiling, "Fceilingtop4", Singlefspacing1-14.8);
                            SetDyn(b_Falseceiling, "PattiLHdistance", fceilingsidedistance - (13.6));
                            SetDyn(b_Falseceiling, "Patticenterholedistance1",centerLeft-8);
                            SetDyn(b_Falseceiling, "Patticenterholedistance2", centerRight-8);
                            SetDyn(b_Falseceiling, "PattiRHdistance", fceilingsidedistance - (13.6));


                            SetVisibility(b_Falseceiling, "Visibility2", Lightvisibility);
                            if (lightCount == 3)
                            {
                                spacing1 = Fceilinglightspacing1 / (lightCount - 1);
                                SetVisibility(b_Falseceiling, "Visibility2", "3Lights");
                                SetDyn(b_Falseceiling, "Light2", spacing1);

                            }
                            else if (lightCount == 4)
                            {

                                spacing2 = Fceilinglightspacing1 / (lightCount - 1);
                                SetVisibility(b_Falseceiling, "Visibility2", "4Lights");
                                SetDyn(b_Falseceiling, "Light1", spacing2);
                                SetDyn(b_Falseceiling, "Light2", spacing2 * 2);

                            }
                            else
                            {
                                spacing3 = Fceilinglightspacing1 / (lightCount - 1);
                                SetVisibility(b_Falseceiling, "Visibility2", "5Lights");
                                SetDyn(b_Falseceiling, "Light1", spacing3);
                                SetDyn(b_Falseceiling, "Light2", spacing3 * 2);
                                SetDyn(b_Falseceiling, "Light3", spacing3 * 3);
                            }
                        }

                    //--------------------------------------
                    //INSERT CABINBOTTOM
                    // --------------------------------------
                    if (ButtonType == "Normal" )
                    {

                        if (Offsetdim == 0)
                        {
                            BlockReference b_cabinbottom = new BlockReference(new Teigha.Geometry.Point3d(-400, 5200, 0), id_cabinbottom);
                            ms.AppendEntity(b_cabinbottom); tr.AddNewlyCreatedDBObject(b_cabinbottom, true);

                            //Cabinbottom
                            SetDyn(b_cabinbottom, "Bottomleftslot1", Cabinbottomleft1);
                            SetDyn(b_cabinbottom, "Bottomleftcenterslot1", Cabinbottomleftcenter);
                            SetDyn(b_cabinbottom, "Bottomleftcenterslot2", Cabinbottomleftcenter);
                            SetDyn(b_cabinbottom, "Bottomleftslot2", Cabinbottomleft3);
                            SetDyn(b_cabinbottom, "Bottomrearslot1", Cabinbottomrear1);
                            SetDyn(b_cabinbottom, "Bottomrearcenter1", Cabinbottomrearcenter);
                            SetDyn(b_cabinbottom, "Bottomrearcenter2", Cabinbottomrearcenter);
                            SetDyn(b_cabinbottom, "Bottomrearslot2", Cabinbottomrear3);                         
                            SetDyn(b_cabinbottom, "Frontarray1", CabinbottomfrontArray);
                            SetDyn(b_cabinbottom, "Frontarray2", CabinbottomfrontArray);                      
                            SetDyn(b_cabinbottom, "cabinbottomfrontcenterslot", Cabinbottomfrontslot / 2);
                            SetDyn(b_cabinbottom, "cabinbottomfrontslot", Cabinbottomfrontslot);
                            SetVisibility(b_cabinbottom, "SlotVisibility", front2, cardepth, Carframetype);
                            double topArr = ReadDyn(b_cabinbottom, "TopArrayDistance");
                            double downArr = ReadDyn(b_cabinbottom, "DownArrayDistance");
                            SetDyn(b_cabinbottom, "TopArray", topArr);
                            SetDyn(b_cabinbottom, "DownArray", downArr);
                           
                        }
                        if (Offsetdim > 0)
                        {
                            BlockReference b_Offsetcabinbottom = new BlockReference(new Teigha.Geometry.Point3d(-400, 5200, 0), id_Offsetcabinbottom);
                            ms.AppendEntity(b_Offsetcabinbottom); tr.AddNewlyCreatedDBObject(b_Offsetcabinbottom, true);
                            SetDyn(b_Offsetcabinbottom, "Bottomleftslot1", Cabinbottomleft1);
                            SetDyn(b_Offsetcabinbottom, "Bottomleftcenterslot1", Cabinbottomleftcenter);
                            SetDyn(b_Offsetcabinbottom, "Bottomleftcenterslot2", Cabinbottomleftcenter);
                            SetDyn(b_Offsetcabinbottom, "Bottomleftslot2", Cabinbottomleft3);
                            SetDyn(b_Offsetcabinbottom, "Bottomrearslot3", Cabinbottomrear1 / 2);
                            SetDyn(b_Offsetcabinbottom, "Bottomrearslot4", Cabinbottomrear1 / 2);
                            SetDyn(b_Offsetcabinbottom, "Bottomrearslot1", Cabinbottomrear1);
                            SetDyn(b_Offsetcabinbottom, "Bottomrearcenter1", Cabinbottomrearcenter);
                            SetDyn(b_Offsetcabinbottom, "Bottomrearcenter2", Cabinbottomrearcenter);
                            SetDyn(b_Offsetcabinbottom, "Bottomrearslot2", Cabinbottomrear3);
                            SetDyn(b_Offsetcabinbottom, "Frontarray1", CabinbottomfrontArray);
                            SetDyn(b_Offsetcabinbottom, "Frontarray2", CabinbottomfrontArray);
                            SetDyn(b_Offsetcabinbottom, "TopArray", (CabinbottomArray - 0.71) - 44.13);
                            SetDyn(b_Offsetcabinbottom, "DownArray", (CabinbottomArray - 1.71) - 42.5);
                            SetDyn(b_Offsetcabinbottom, "Offset", (Offsetdim + 27.5) - 50);
                            SetDyn(b_Offsetcabinbottom, "cabinbottomfrontslot", Cabinbottomfrontslot);
                            SetDyn(b_Offsetcabinbottom, "Cabinbottomfrontcenterslot", Cabinbottomfrontslot / 2);
                            SetVisibility(b_Offsetcabinbottom, "Visibility3", front2, cardepth, Carframetype);
                        }
                        /*if (Passengers==8)
                        {
                            double totalbottomdepth = ((Cabinbottomleft1 * 2) + (Cabinbottomleftcenter * 2) + 78.01 + 108.01 + 75 + 75)/2;
                            BlockReference b_8Passengercabinbottom = new BlockReference(new Teigha.Geometry.Point3d(-400, 5200, 0), id_8passengercabinbottom);
                            ms.AppendEntity(b_8Passengercabinbottom); tr.AddNewlyCreatedDBObject(b_8Passengercabinbottom, true);
                            //Cabinbottom
                            SetDyn(b_8Passengercabinbottom, "Bottomleftslot1", Cabinbottomleft1);
                            SetDyn(b_8Passengercabinbottom, "Bottomleftcenterslot1", Cabinbottomleftcenter);
                            SetDyn(b_8Passengercabinbottom, "Bottomleftcenterslot2", Cabinbottomleftcenter);
                            SetDyn(b_8Passengercabinbottom, "Bottomleftslot2", Cabinbottomleft3);
                            SetDyn(b_8Passengercabinbottom, "Bottomleftslot3", Cabinbottomleft3/2);
                            SetDyn(b_8Passengercabinbottom, "Bottomrearslot1", Cabinbottomrear1);
                            SetDyn(b_8Passengercabinbottom, "Bottomrearcenter1", Cabinbottomrearcenter);
                            SetDyn(b_8Passengercabinbottom, "Bottomrearcenter2", Cabinbottomrearcenter);
                            SetDyn(b_8Passengercabinbottom, "Bottomrearslot2", Cabinbottomrear3);
                            SetDyn(b_8Passengercabinbottom, "Bottomrearslot3", Cabinbottomrear1/2);
                            SetDyn(b_8Passengercabinbottom, "Bottomrearslot4", Cabinbottomrear3 / 2);
                            SetDyn(b_8Passengercabinbottom, "Cabinbottomfrontslot", Cabinbottomfrontslot);
                            SetDyn(b_8Passengercabinbottom, "Cabinbottomfrontcenterslot", Cabinbottomfrontslot/2);
                            SetDyn(b_8Passengercabinbottom, "TopArray", (totalbottomdepth+1)-26.79);
                            SetDyn(b_8Passengercabinbottom, "DownArray", (totalbottomdepth-1)-24.79);
                            SetVisibility(b_8Passengercabinbottom, "Visibility3", front2);
                        }*/
                        //--------------------------------------
                        //INSERT SINGLECABINTOP
                        // --------------------------------------

                        if (Cabintoptype == "Single " +
                            "" +
                            "Top" && (Offsetdim == 0))

                        {
                            BlockReference b_cabinsingletop = new BlockReference(new Teigha.Geometry.Point3d(-400, 2700, 0), id_cabinSingletop);
                            ms.AppendEntity(b_cabinsingletop); tr.AddNewlyCreatedDBObject(b_cabinsingletop, true);
                            //Cabinsingletop
                            SetDyn(b_cabinsingletop, "Bottomleftslot1", Cabinbottomleft1);
                            SetDyn(b_cabinsingletop, "Bottomleftcenterslot1", Cabinbottomleftcenter);
                            SetDyn(b_cabinsingletop, "Bottomleftcenterslot2", Cabinbottomleftcenter);
                            SetDyn(b_cabinsingletop, "Bottomleftslot2", Cabinbottomleft3);
                            SetDyn(b_cabinsingletop, "Bottomrearslot1", Cabinbottomrear1);
                            SetDyn(b_cabinsingletop, "Bottomrearcenter1", Cabinbottomrearcenter);
                            SetDyn(b_cabinsingletop, "Bottomrearcenter2", Cabinbottomrearcenter);
                            SetDyn(b_cabinsingletop, "Bottomrearslot2", Cabinbottomrear3);
                            SetDyn(b_cabinsingletop, "cabinbottomfrontslot", Cabinbottomfrontslot);
                            SetDyn(b_cabinsingletop, "cabinbottomfrontcenterslot", Cabintoppelmetdistance3 + 85 + (Cabinbottomfrontslot / 2));
                            SetDyn(b_cabinsingletop, "cabintoppelmetdistance3", Cabintoppelmetdistance3);
                            SetDyn(b_cabinsingletop, "cabintoppelmetdistance2", Cabintoppelmetdistance2);
                            SetDyn(b_cabinsingletop, "cabintoppelmetdistance1", Cabintoppelmetdistance1);                         
                            SetDyn(b_cabinsingletop, "Fceilingslot1", ((((carwidth - (rear2constant + 70)) / 2) + rear2constant)) / 2);
                            SetDyn(b_cabinsingletop, "Fceilingslot2", ((((carwidth - (rear2constant + 70)) / 2) + rear2constant)) / 2);
                            SetVisibility(b_cabinsingletop, "SlotVisibility", front2, cardepth, Carframetype);
                            double topArr = ReadDyn(b_cabinsingletop, "TopArrayDistance");
                            double downArr = ReadDyn(b_cabinsingletop, "DownArrayDistance");
                            SetDyn(b_cabinsingletop, "Topinarray", topArr);
                            SetDyn(b_cabinsingletop, "Downinarray", downArr);
                            SetDyn(b_cabinsingletop, "Toparray", ReadDyn(b_cabinsingletop, "TopArrayDistance1"));
                            SetDyn(b_cabinsingletop, "Downarray", ReadDyn(b_cabinsingletop, "DownArrayDistance1"));

                        }
                        //--------------------------------------
                        //INSERT DOUBLECABINTOP
                        // --------------------------------------

                        else if (Cabintoptype == "Double Top" && (Offsetdim == 0))
                        {
                            BlockReference b_cabindoubletop = new BlockReference(new Teigha.Geometry.Point3d(-400, 2700, 0), id_cabinDoubletop);
                            ms.AppendEntity(b_cabindoubletop); tr.AddNewlyCreatedDBObject(b_cabindoubletop, true);
                            //Cabindoubletop
                            SetDyn(b_cabindoubletop, "Bottomleftslot1", Cabinbottomleft1);
                            SetDyn(b_cabindoubletop, "Bottomleftcenterslot1", Cabinbottomleftcenter - 27.63);
                            SetDyn(b_cabindoubletop, "Bottomleftcenterslot2", Cabinbottomleftcenter);
                            SetDyn(b_cabindoubletop, "Bottomleftslot2", Cabinbottomleft3);
                            SetDyn(b_cabindoubletop, "Bottomrearslot1", Cabinbottomrear1);
                            SetDyn(b_cabindoubletop, "Bottomrearcenter1", Cabinbottomrearcenter);
                            SetDyn(b_cabindoubletop, "Bottomrearcenter2", Cabinbottomrearcenter);
                            SetDyn(b_cabindoubletop, "Bottomrearslot2", Cabinbottomrear3);
                            //SetDyn(b_cabindoubletop, "cabinbottomfrontslot", Cabinbottomfrontslot);
                            SetDyn(b_cabindoubletop, "frontcenterslot",(Cabintoppelmetdistance1*3)+85+(Cabinbottomfrontslot/2));
                            SetDyn(b_cabindoubletop, "cabintoppelmetdistance2", Cabintoppelmetdistance2);
                            SetDyn(b_cabindoubletop, "cabintoppelmetdistance1", Cabintoppelmetdistance1);
                            SetDyn(b_cabindoubletop, "cabintoppelmetdistance3", Cabintoppelmetdistance3);                        
                            SetDyn(b_cabindoubletop, "Fceilingslot1", ((((carwidth - (rear2constant + 70)) / 2) + rear2constant)) / 2);
                            SetDyn(b_cabindoubletop, "Fceilingslot2", ((((carwidth - (rear2constant + 70)) / 2) + rear2constant)) / 2);
                            double topArr = ReadDyn(b_cabindoubletop, "TopArrayDistance1");
                            double downArr = ReadDyn(b_cabindoubletop, "DownArrayDistance1");
                            SetDyn(b_cabindoubletop, "TopArray", topArr);
                            SetDyn(b_cabindoubletop, "DownArray", downArr);
                            SetDyn(b_cabindoubletop, "TopArray1", ReadDyn(b_cabindoubletop, "TopArrayDistance2"));
                            SetDyn(b_cabindoubletop, "DownArray1", ReadDyn(b_cabindoubletop, "DownArrayDistance2"));
                            SetVisibility(b_cabindoubletop,"SlotVisibility",front2, cardepth, Carframetype);

                        }
                        if (Cabintoptype == "Single " +
                            "" +
                            "Top" && (Offsetdim > 0))

                        {
                            BlockReference b_OffsetcabinSingletop = new BlockReference(new Teigha.Geometry.Point3d(-400, 2700, 0), id_OffsetcabinSingletop);
                            ms.AppendEntity(b_OffsetcabinSingletop); tr.AddNewlyCreatedDBObject(b_OffsetcabinSingletop, true);
                            SetDyn(b_OffsetcabinSingletop, "Bottomleftslot1", Cabinbottomleft1);
                            SetDyn(b_OffsetcabinSingletop, "Bottomleftcenterslot1", Cabinbottomleftcenter);
                            SetDyn(b_OffsetcabinSingletop, "Bottomleftcenterslot2", Cabinbottomleftcenter);
                            SetDyn(b_OffsetcabinSingletop, "Bottomleftslot2", Cabinbottomleft3);
                            SetDyn(b_OffsetcabinSingletop, "Bottomrearslot1", Cabinbottomrear1);
                            SetDyn(b_OffsetcabinSingletop, "Bottomrearcenter1", Cabinbottomrearcenter);
                            SetDyn(b_OffsetcabinSingletop, "Bottomrearcenter2", Cabinbottomrearcenter);
                            SetDyn(b_OffsetcabinSingletop, "Bottomrearslot2", Cabinbottomrear3);
                            SetDyn(b_OffsetcabinSingletop, "Toparray", totalsingletopdepth - 112.5);
                            SetDyn(b_OffsetcabinSingletop, "Downarray", totalsingletopdepth - 112.5);
                            SetDyn(b_OffsetcabinSingletop, "Topinarray", totalsingletopdepth - 47.5);
                            SetDyn(b_OffsetcabinSingletop, "Downinarray", totalsingletopdepth - 47.5);
                            SetDyn(b_OffsetcabinSingletop, "Offset", (Offsetdim + 27.5) - 50);
                            SetDyn(b_OffsetcabinSingletop, "cabinbottomfrontslot", Cabinbottomfrontslot);
                            SetDyn(b_OffsetcabinSingletop, "Cabinbottomfrontcenterslot", Cabinbottomfrontslot / 2);
                            SetDyn(b_OffsetcabinSingletop, "cabintoppelmetdistance3", Cabintoppelmetdistance3 + Cabinbottomfrontslot + 85);
                            SetDyn(b_OffsetcabinSingletop, "cabintoppelmetdistance2", Cabintoppelmetdistance2 + Cabinbottomfrontslot + 85);
                            SetDyn(b_OffsetcabinSingletop, "cabintoppelmetdistance1", Cabintoppelmetdistance1 + Cabinbottomfrontslot + 85);
                            SetDyn(b_OffsetcabinSingletop, "Fceilingslot1", ((((carwidth - (rear2constant + 70)) / 2) + rear2constant)) / 2);
                            SetDyn(b_OffsetcabinSingletop, "Fceilingslot2", ((((carwidth - (rear2constant + 70)) / 2) + rear2constant)) / 2);
                            SetVisibility(b_OffsetcabinSingletop, "SlotVisibility", front2, cardepth, Carframetype);
                        }
                        else if (Cabintoptype == "Double Top" && (Offsetdim > 0))
                        {
                            BlockReference b_Offsetcabindoubletop = new BlockReference(new Teigha.Geometry.Point3d(-400, 2700, 0), id_Offsetcabindoubletop);
                            ms.AppendEntity(b_Offsetcabindoubletop); tr.AddNewlyCreatedDBObject(b_Offsetcabindoubletop, true);
                            SetDyn(b_Offsetcabindoubletop, "Bottomleftslot1", Cabinbottomleft1);
                            SetDyn(b_Offsetcabindoubletop, "Bottomleftcenterslot1", Cabinbottomleftcenter);
                            SetDyn(b_Offsetcabindoubletop, "Bottomleftcenterslot2", Cabinbottomleftcenter - 27.63);
                            SetDyn(b_Offsetcabindoubletop, "Bottomleftslot2", Cabinbottomleft3);
                            SetDyn(b_Offsetcabindoubletop, "Bottomrearslot3", Cabinbottomrear1 / 2);
                            SetDyn(b_Offsetcabindoubletop, "Bottomrearslot4", Cabinbottomrear1 / 2);
                            SetDyn(b_Offsetcabindoubletop, "Bottomrearslot1", Cabinbottomrear1);
                            SetDyn(b_Offsetcabindoubletop, "Bottomrearcenter1", Cabinbottomrearcenter);
                            SetDyn(b_Offsetcabindoubletop, "Bottomrearcenter2", Cabinbottomrearcenter);
                            SetDyn(b_Offsetcabindoubletop, "Bottomrearslot2", Cabinbottomrear3);
                            SetDyn(b_Offsetcabindoubletop, "Topuparray1", doubletopuparray - 79.28);
                            SetDyn(b_Offsetcabindoubletop, "Topuparray2", doubletopuparray - 79.28);
                            SetDyn(b_Offsetcabindoubletop, "Topdownarray1", doubletopdownarray - 94.03);
                            SetDyn(b_Offsetcabindoubletop, "Topdownarray2", doubletopdownarray - 94.03);
                            SetDyn(b_Offsetcabindoubletop, "Offset", (Offsetdim + 27.5) - 50);
                            SetDyn(b_Offsetcabindoubletop, "cabinbottomfrontslot", Cabinbottomfrontslot);
                            SetDyn(b_Offsetcabindoubletop, "Cabinbottomfrontcenterslot", Cabinbottomfrontslot / 2);
                            SetDyn(b_Offsetcabindoubletop, "cabintoppelmetdistance3", Cabintoppelmetdistance3 + Cabinbottomfrontslot + 85);
                            SetDyn(b_Offsetcabindoubletop, "cabintoppelmetdistance2", Cabintoppelmetdistance2 + Cabinbottomfrontslot + 85);
                            SetDyn(b_Offsetcabindoubletop, "cabintoppelmetdistance1", Cabintoppelmetdistance1 + Cabinbottomfrontslot + 85);
                            SetDyn(b_Offsetcabindoubletop, "Fceilingslot1", ((((carwidth - (rear2constant + 70)) / 2) + rear2constant)) / 2);
                            SetDyn(b_Offsetcabindoubletop, "Fceilingslot2", ((((carwidth - (rear2constant + 70)) / 2) + rear2constant)) / 2);
                            SetVisibility(b_Offsetcabindoubletop, "SlotVisibility", front2, cardepth, Carframetype);

                        }
                    }
                    else
                    {
                        if (Offsetdim == 0)
                        {

                            //TCabinbottom
                            BlockReference b_Tcabinbottom = new BlockReference(new Teigha.Geometry.Point3d(-400, 5200, 0), id_Tcabinbottom);
                            ms.AppendEntity(b_Tcabinbottom); tr.AddNewlyCreatedDBObject(b_Tcabinbottom, true);

                            SetDyn(b_Tcabinbottom, "Bottomleftslot1", Cabinbottomleft1);
                            SetDyn(b_Tcabinbottom, "Bottomleftcenterslot1", Cabinbottomleftcenter);
                            SetDyn(b_Tcabinbottom, "Bottomleftcenterslot2", Cabinbottomleftcenter);
                            SetDyn(b_Tcabinbottom, "Bottomleftslot2", Cabinbottomleft3);
                            SetDyn(b_Tcabinbottom, "Bottomrearslot1", Cabinbottomrear1);
                            SetDyn(b_Tcabinbottom, "Bottomrearcenter1", Cabinbottomrearcenter);
                            SetDyn(b_Tcabinbottom, "Bottomrearcenter2", Cabinbottomrearcenter);
                            SetDyn(b_Tcabinbottom, "Bottomrearslot2", Cabinbottomrear3);
                            SetDyn(b_Tcabinbottom, "Frontarray1", CabinbottomfrontArray);
                            SetDyn(b_Tcabinbottom, "Frontarray2", CabinbottomfrontArray);
                            SetDyn(b_Tcabinbottom, "cabinbottomfrontslot", Cabinbottomfrontslot);
                            SetDyn(b_Tcabinbottom, "cabinbottomfrontcenterslot", Cabinbottomfrontslot / 2);
                            SetVisibility(b_Tcabinbottom, "SlotVisibility", front2, cardepth, Carframetype);
                            double topArr = ReadDyn(b_Tcabinbottom, "TopArrayDistance");
                            double downArr = ReadDyn(b_Tcabinbottom, "DownArrayDistance");
                            SetDyn(b_Tcabinbottom, "TopArray", topArr);
                            SetDyn(b_Tcabinbottom, "DownArray", downArr);


                            //TCabinsingletop
                            if (Cabintoptype == "Single Top")
                            {
                                BlockReference b_Tcabinsingletop = new BlockReference(new Teigha.Geometry.Point3d(-400, 2700, 0), id_TcabinSingletop);
                                ms.AppendEntity(b_Tcabinsingletop); tr.AddNewlyCreatedDBObject(b_Tcabinsingletop, true);
                                SetDyn(b_Tcabinsingletop, "Bottomleftslot1", Cabinbottomleft1);
                                SetDyn(b_Tcabinsingletop, "Bottomleftcenterslot1", Cabinbottomleftcenter);
                                SetDyn(b_Tcabinsingletop, "Bottomleftcenterslot2", Cabinbottomleftcenter);
                                SetDyn(b_Tcabinsingletop, "Bottomleftslot2", Cabinbottomleft3);
                                SetDyn(b_Tcabinsingletop, "Bottomrearslot1", Cabinbottomrear1);
                                SetDyn(b_Tcabinsingletop, "Bottomrearcenter1", Cabinbottomrearcenter);
                                SetDyn(b_Tcabinsingletop, "Bottomrearcenter2", Cabinbottomrearcenter);
                                SetDyn(b_Tcabinsingletop, "Bottomrearslot2", Cabinbottomrear3);
                                SetDyn(b_Tcabinsingletop, "cabinbottomfrontcenterslot", Cabintoppelmetdistance3 + 85 + (Cabinbottomfrontslot / 2));
                                SetDyn(b_Tcabinsingletop, "cabintoppelmetdistance3", Cabintoppelmetdistance3);
                                SetDyn(b_Tcabinsingletop, "cabintoppelmetdistance2", Cabintoppelmetdistance2);
                                SetDyn(b_Tcabinsingletop, "cabintoppelmetdistance1", Cabintoppelmetdistance1);
                                SetDyn(b_Tcabinsingletop, "Fceilingslot1", ((((carwidth - (rear2constant + 70)) / 2) + rear2constant)) / 2);
                                SetDyn(b_Tcabinsingletop, "Fceilingslot2", ((((carwidth - (rear2constant + 70)) / 2) + rear2constant)) / 2);
                                SetVisibility(b_Tcabinsingletop, "SlotVisibility", front2, cardepth, Carframetype);
                                topArr = ReadDyn(b_Tcabinsingletop, "TopArrayDistance");
                                downArr = ReadDyn(b_Tcabinsingletop, "DownArrayDistance");
                                SetDyn(b_Tcabinsingletop, "Toparray", topArr);
                                SetDyn(b_Tcabinsingletop, "Downarray", downArr);
                                SetDyn(b_Tcabinsingletop, "Toparray1", ReadDyn(b_Tcabinsingletop, "TopArrayDistance1"));
                                SetDyn(b_Tcabinsingletop, "Downarray1", ReadDyn(b_Tcabinsingletop, "DownArrayDistance1"));

                            }

                            //TDoubleTop
                            else
                            {
                                BlockReference b_TOptidoubletop = new BlockReference(new Teigha.Geometry.Point3d(-400, 2700, 0), id_TOptidoubletop);
                                ms.AppendEntity(b_TOptidoubletop); tr.AddNewlyCreatedDBObject(b_TOptidoubletop, true);
                                //Cabindoubletop
                                SetDyn(b_TOptidoubletop, "Bottomleftslot1", Cabinbottomleft1);
                                SetDyn(b_TOptidoubletop, "Bottomleftcenterslot1", Cabinbottomleftcenter - 27.63);
                                SetDyn(b_TOptidoubletop, "Bottomleftcenterslot2", Cabinbottomleftcenter);
                                SetDyn(b_TOptidoubletop, "Bottomleftslot2", Cabinbottomleft3);
                                SetDyn(b_TOptidoubletop, "Bottomrearslot1", Cabinbottomrear1);
                                SetDyn(b_TOptidoubletop, "Bottomrearcenter1", Cabinbottomrearcenter);
                                SetDyn(b_TOptidoubletop, "Bottomrearcenter2", Cabinbottomrearcenter);
                                SetDyn(b_TOptidoubletop, "Bottomrearslot2", Cabinbottomrear3);
                                SetDyn(b_TOptidoubletop, "frontcenterslot", Cabintoppelmetdistance3 + 85 + (Cabinbottomfrontslot / 2));
                                SetDyn(b_TOptidoubletop, "cabintoppelmetdistance3", Cabintoppelmetdistance3);
                                SetDyn(b_TOptidoubletop, "cabintoppelmetdistance2", Cabintoppelmetdistance2);
                                SetDyn(b_TOptidoubletop, "cabintoppelmetdistance1", Cabintoppelmetdistance1);
                                SetDyn(b_TOptidoubletop, "Fceilingslot1", ((((carwidth - (rear2constant + 70)) / 2) + rear2constant)) / 2);
                                SetDyn(b_TOptidoubletop, "Fceilingslot2", ((((carwidth - (rear2constant + 70)) / 2) + rear2constant)) / 2);
                                topArr = ReadDyn(b_TOptidoubletop, "TopArrayDistance");
                                downArr = ReadDyn(b_TOptidoubletop, "DownArrayDistance");
                                SetDyn(b_TOptidoubletop, "TopArray", topArr);
                                SetDyn(b_TOptidoubletop, "DownArray", downArr);
                                SetDyn(b_TOptidoubletop, "TopArray1", ReadDyn(b_TOptidoubletop, "TopArrayDistance1"));
                                SetDyn(b_TOptidoubletop, "DownArray1", ReadDyn(b_TOptidoubletop, "DownArrayDistance1"));
                                SetVisibility(b_TOptidoubletop, "SlotVisibility", front2, cardepth, Carframetype);

                            }
                        }
                        if (Offsetdim > 0)
                        {
                            BlockReference b_TOffsetOptibottom = new BlockReference(new Teigha.Geometry.Point3d(-400, 5200, 0), id_TOffsetOptibottom);
                            ms.AppendEntity(b_TOffsetOptibottom); tr.AddNewlyCreatedDBObject(b_TOffsetOptibottom, true);
                            SetDyn(b_TOffsetOptibottom, "Bottomleftslot1", Cabinbottomleft1);
                            SetDyn(b_TOffsetOptibottom, "Bottomleftcenterslot1", Cabinbottomleftcenter);
                            SetDyn(b_TOffsetOptibottom, "Bottomleftcenterslot2", Cabinbottomleftcenter);
                            SetDyn(b_TOffsetOptibottom, "Bottomleftslot2", Cabinbottomleft3);
                            SetDyn(b_TOffsetOptibottom, "Bottomrearslot3", Cabinbottomrear1 / 2);
                            SetDyn(b_TOffsetOptibottom, "Bottomrearslot4", Cabinbottomrear1 / 2);
                            SetDyn(b_TOffsetOptibottom, "Bottomrearslot1", Cabinbottomrear1);
                            SetDyn(b_TOffsetOptibottom, "Bottomrearcenter1", Cabinbottomrearcenter);
                            SetDyn(b_TOffsetOptibottom, "Bottomrearcenter2", Cabinbottomrearcenter);
                            SetDyn(b_TOffsetOptibottom, "Bottomrearslot2", Cabinbottomrear3);
                            SetDyn(b_TOffsetOptibottom, "Frontarray1", CabinbottomfrontArray);
                            SetDyn(b_TOffsetOptibottom, "Frontarray2", CabinbottomfrontArray);
                            double topArr = ReadDyn(b_TOffsetOptibottom, "TopArrayDistance");
                            double downArr = ReadDyn(b_TOffsetOptibottom, "DownArrayDistance");
                            SetDyn(b_TOffsetOptibottom, "Toparray", topArr);
                            SetDyn(b_TOffsetOptibottom, "Downarray", downArr);
                            SetDyn(b_TOffsetOptibottom, "Offset", (Offsetdim + 27.5) - 50);
                            SetDyn(b_TOffsetOptibottom, "cabinbottomfrontslot", Cabinbottomfrontslot);
                            SetDyn(b_TOffsetOptibottom, "cabinbottomfrontcenterslot", Cabinbottomfrontslot / 2);
                            SetVisibility(b_TOffsetOptibottom, "Visibility3", front2, cardepth, Carframetype);

                            if (Cabintoptype == "Single " +
                               "" +
                               "Top")

                            {
                                BlockReference b_TOffsetOptisingletop = new BlockReference(new Teigha.Geometry.Point3d(-400, 2700, 0),id_TOffsetOptisingletop);
                                ms.AppendEntity(b_TOffsetOptisingletop); tr.AddNewlyCreatedDBObject(b_TOffsetOptisingletop, true);
                                SetDyn(b_TOffsetOptisingletop, "Bottomleftslot1", Cabinbottomleft1);
                                SetDyn(b_TOffsetOptisingletop, "Bottomleftcenterslot1", Cabinbottomleftcenter);
                                SetDyn(b_TOffsetOptisingletop, "Bottomleftcenterslot2", Cabinbottomleftcenter);
                                SetDyn(b_TOffsetOptisingletop, "Bottomleftslot2", Cabinbottomleft3);
                                SetDyn(b_TOffsetOptisingletop, "Bottomrearslot1", Cabinbottomrear1);
                                SetDyn(b_TOffsetOptisingletop, "Bottomrearcenter1", Cabinbottomrearcenter);
                                SetDyn(b_TOffsetOptisingletop, "Bottomrearcenter2", Cabinbottomrearcenter);
                                SetDyn(b_TOffsetOptisingletop, "Bottomrearslot2", Cabinbottomrear3);
                                topArr = ReadDyn(b_TOffsetOptisingletop, "TopArrayDistance");
                                downArr = ReadDyn(b_TOffsetOptisingletop, "DownArrayDistance");
                                SetDyn(b_TOffsetOptisingletop, "Toparray", topArr);
                                SetDyn(b_TOffsetOptisingletop, "Downarray", downArr);
                                SetDyn(b_TOffsetOptisingletop, "Toparray1", ReadDyn(b_TOffsetOptisingletop, "TopArrayDistance1"));
                                SetDyn(b_TOffsetOptisingletop, "Downarray1", ReadDyn(b_TOffsetOptisingletop, "DownArrayDistance1"));
                                SetDyn(b_TOffsetOptisingletop, "Offset", (Offsetdim + 27.5) - 50);
                                SetDyn(b_TOffsetOptisingletop, "cabinbottomfrontslot", Cabinbottomfrontslot);
                                SetDyn(b_TOffsetOptisingletop, "cabinbottomfrontcenterslot", Cabinbottomfrontslot / 2);
                                SetDyn(b_TOffsetOptisingletop, "cabintoppelmetdistance3", Cabintoppelmetdistance3 + Cabinbottomfrontslot + 85);
                                SetDyn(b_TOffsetOptisingletop, "cabintoppelmetdistance2", Cabintoppelmetdistance2 + Cabinbottomfrontslot + 85);
                                SetDyn(b_TOffsetOptisingletop, "cabintoppelmetdistance1", Cabintoppelmetdistance1 + Cabinbottomfrontslot + 85);
                                SetDyn(b_TOffsetOptisingletop, "Fceilingslot1", ((((carwidth - (rear2constant + 70)) / 2) + rear2constant)) / 2);
                                SetDyn(b_TOffsetOptisingletop, "Fceilingslot2", ((((carwidth - (rear2constant + 70)) / 2) + rear2constant)) / 2);
                                SetVisibility(b_TOffsetOptisingletop, "SlotVisibility", front2, cardepth, Carframetype);
                            }
                            else { 
                                BlockReference b_TOffsetOptidoubletop = new BlockReference(new Teigha.Geometry.Point3d(-400, 2700, 0), id_TOffsetOptidoubletop);
                                ms.AppendEntity(b_TOffsetOptidoubletop); tr.AddNewlyCreatedDBObject(b_TOffsetOptidoubletop, true);
                                SetDyn(b_TOffsetOptidoubletop, "Bottomleftslot1", Cabinbottomleft1);
                                SetDyn(b_TOffsetOptidoubletop, "Bottomleftcenterslot1", Cabinbottomleftcenter);
                                SetDyn(b_TOffsetOptidoubletop, "Bottomleftcenterslot2", Cabinbottomleftcenter - 27.63);
                                SetDyn(b_TOffsetOptidoubletop, "Bottomleftslot2", Cabinbottomleft3);
                                SetDyn(b_TOffsetOptidoubletop, "Bottomrearslot3", Cabinbottomrear1 / 2);
                                SetDyn(b_TOffsetOptidoubletop, "Bottomrearslot4", Cabinbottomrear1 / 2);
                                SetDyn(b_TOffsetOptidoubletop, "Bottomrearslot1", Cabinbottomrear1);
                                SetDyn(b_TOffsetOptidoubletop, "Bottomrearcenter1", Cabinbottomrearcenter);
                                SetDyn(b_TOffsetOptidoubletop, "Bottomrearcenter2", Cabinbottomrearcenter);
                                SetDyn(b_TOffsetOptidoubletop, "Bottomrearslot2", Cabinbottomrear3);
                                topArr = ReadDyn(b_TOffsetOptidoubletop, "TopArrayDistance");
                                downArr = ReadDyn(b_TOffsetOptidoubletop, "DownArrayDistance");
                                SetDyn(b_TOffsetOptidoubletop, "TopArray", topArr);
                                SetDyn(b_TOffsetOptidoubletop, "DownArray", downArr);
                                SetDyn(b_TOffsetOptidoubletop, "TopArray1", ReadDyn(b_TOffsetOptidoubletop, "TopArrayDistance1"));
                                SetDyn(b_TOffsetOptidoubletop, "DownArray1", ReadDyn(b_TOffsetOptidoubletop, "DownArrayDistance1"));
                                SetDyn(b_TOffsetOptidoubletop, "Offset", (Offsetdim + 27.5) - 50);
                                SetDyn(b_TOffsetOptidoubletop, "cabinbottomfrontslot", Cabinbottomfrontslot);
                                SetDyn(b_TOffsetOptidoubletop, "cabinbottomfrontcenterslot", Cabinbottomfrontslot / 2);
                                SetDyn(b_TOffsetOptidoubletop, "cabintoppelmetdistance3", Cabintoppelmetdistance3 + Cabinbottomfrontslot + 85);
                                SetDyn(b_TOffsetOptidoubletop, "cabintoppelmetdistance2", Cabintoppelmetdistance2 + Cabinbottomfrontslot + 85);
                                SetDyn(b_TOffsetOptidoubletop, "cabintoppelmetdistance1", Cabintoppelmetdistance1 + Cabinbottomfrontslot + 85);
                                SetDyn(b_TOffsetOptidoubletop, "Fceilingslot1", ((((carwidth - (rear2constant + 70)) / 2) + rear2constant)) / 2);
                                SetDyn(b_TOffsetOptidoubletop, "Fceilingslot2", ((((carwidth - (rear2constant + 70)) / 2) + rear2constant)) / 2);
                                SetVisibility(b_TOffsetOptidoubletop, "SlotVisibility", front2, cardepth, Carframetype);

                            }
                        }
                    }

                                                                     
                    tr.Commit();
                    }

                }
               
                MessageBox.Show("Panels updated successfully!");
                ZoomAllCentered();
               
            }

        public static void SetVisibility(BlockReference br, string state)
        {
            if (!br.IsDynamicBlock) return;

            foreach (DynamicBlockReferenceProperty prop
                     in br.DynamicBlockReferencePropertyCollection)
            {
                if (prop.PropertyName == "Visibility8")
                {
                    prop.Value = state;   // MUST match state name exactly
                    break;
                }
            }
        }

        private static double AdvanceX(BlockReference br, double insertX, double intendedWidth, double gap)
        {
            Document doc = IntelliCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument;
            Editor ed = doc.Editor;
            double actualWidth = intendedWidth;
            try
            {
                Extents3d ext = br.GeometricExtents;
                double measured = ext.MaxPoint.X - ext.MinPoint.X;
                if (measured > 0.001)
                {
                    actualWidth = measured;
                    if (Math.Abs(measured - intendedWidth) > 0.5)
                        ed.WriteMessage($"\n[INFO] Panel width drift: intended {intendedWidth:0.##}, actual {measured:0.##} at X={insertX:0.##}.");
                }
            }
            catch
            {
                ed.WriteMessage($"\n[WARN] Could not read GeometricExtents at X={insertX:0.##}; using intended width {intendedWidth:0.##}.");
            }
            return insertX + intendedWidth + gap;
        }

        private static void DeleteFalseCeiling(string blockName)
        {
            Document doc = IntelliCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;

            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
                BlockTableRecord ms =
                    (BlockTableRecord)tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);

                foreach (ObjectId id in ms)
                {
                    if (!id.ObjectClass.IsDerivedFrom(RXObject.GetClass(typeof(BlockReference))))
                        continue;

                    BlockReference br = (BlockReference)tr.GetObject(id, OpenMode.ForWrite);

                    BlockTableRecord btr =
                        (BlockTableRecord)tr.GetObject(br.BlockTableRecord, OpenMode.ForRead);

                    if (btr.Name.Equals(blockName, StringComparison.OrdinalIgnoreCase))
                    {
                        br.Erase();
                    }
                }

                tr.Commit();
            }
        }
       
            

        private static void ZoomAllCentered()
        {
            Document doc = IntelliCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument;
            Editor ed = doc.Editor;
            Database db = doc.Database;

            using (doc.LockDocument())
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                Extents3d ext = new Extents3d();

                BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
                BlockTableRecord ms = (BlockTableRecord)tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForRead);

                foreach (ObjectId id in ms)
                {
                    Entity ent = tr.GetObject(id, OpenMode.ForRead) as Entity;
                    if (ent != null)
                    {
                        try { ext.AddExtents(ent.GeometricExtents); } catch { }
                    }
                }

                ViewTableRecord view = new ViewTableRecord();
                view.CenterPoint = new Point2d(
                    (ext.MinPoint.X + ext.MaxPoint.X) / 2,
                    (ext.MinPoint.Y + ext.MaxPoint.Y) / 2
                );

                view.Width = ext.MaxPoint.X - ext.MinPoint.X;
                view.Height = ext.MaxPoint.Y - ext.MinPoint.Y;

                ed.SetCurrentView(view);
                tr.Commit();
            }
        }

        public static void WriteSimpleTexts(string LightType,string job_no,string customername)
        {
            Document doc = IntelliCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;

            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
                BlockTableRecord ms =
                    (BlockTableRecord)tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);

                // Up Bend
                DBText up = new DBText();
                up.TextString = "Up Bend";
                up.Height = 120;
                up.Position = new Point3d(40,800, 0);
                ms.AppendEntity(up);
                tr.AddNewlyCreatedDBObject(up, true);

                // Down Bend
                DBText down = new DBText();
                down.TextString = "Down Bend";
                down.Height = 120;
                down.Position = new Point3d(0,3570, 0);
                ms.AppendEntity(down);
                tr.AddNewlyCreatedDBObject(down, true);

                // Cabin Panel Finish
                DBText finish = new DBText();
                finish.TextString = "Cabin Panel Finish: SS Hairline Finish 430";
                finish.Height = 120;
                finish.Position = new Point3d(6150,1300, 0);
                ms.AppendEntity(finish);
                tr.AddNewlyCreatedDBObject(finish, true);

                //Lighttype
                /*DBText Light_Type = new DBText();
                Light_Type.TextString = LightType;
                Light_Type.Height = 120;
                Light_Type.Position = new Point3d(5300, 1700, 0);
                Light_Type.ColorIndex = 1; // optional (red)
                ms.AppendEntity(Light_Type);
                tr.AddNewlyCreatedDBObject(Light_Type, true);*/
                //job no
                DBText Job_No = new DBText();
                Job_No.TextString = "Job No: "+job_no;
                Job_No.Height =90;
                Job_No.Position = new Point3d(-890,5650, 0);
                Job_No.ColorIndex = 1; // optional (red)
                ms.AppendEntity(Job_No);
                tr.AddNewlyCreatedDBObject(Job_No, true);
                //customer name
                DBText Customer_Name = new DBText();
                Customer_Name.TextString = "Customer Name: " + customername;
                Customer_Name.Height = 90;
                Customer_Name.Position = new Point3d(-890, 5510, 0);
                Customer_Name.ColorIndex = 1; // optional (red)
                ms.AppendEntity(Customer_Name);
                tr.AddNewlyCreatedDBObject(Customer_Name, true);

                tr.Commit();
            }
        }

        public static void InsertOptiProjectDetails(
        string jobNo,
        string customerName,
       
        string designedBy,
        string checkedBy)
        {
            Document doc = IntelliCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;

            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);

                if (!bt.Has("OptiProjectdetails"))
                    return;

                BlockTableRecord ms =
                    (BlockTableRecord)tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);

                // Insert point
                Point3d insPt = new Point3d(7858.33, 449, 0);

                BlockReference br =
     new BlockReference(insPt, bt["OptiProjectdetails"]);

                ms.AppendEntity(br);
                tr.AddNewlyCreatedDBObject(br, true);
                // 🔴 REQUIRED
                BlockTableRecord btr =
     (BlockTableRecord)tr.GetObject(bt["OptiProjectdetails"], OpenMode.ForWrite);


        
                foreach (ObjectId id in btr)
                {
                    if (id.ObjectClass == RXClass.GetClass(typeof(AttributeDefinition)))
                    {
                        AttributeDefinition ad =
                            (AttributeDefinition)tr.GetObject(id, OpenMode.ForRead);

                        if (ad.Constant) continue;

                        AttributeReference ar = new AttributeReference();
                        ar.SetAttributeFromBlock(ad, br.BlockTransform);

                        switch (ad.Tag.ToUpper())
                        {
                            case "JOBNO":
                                ar.TextString = "Job No: " + jobNo;
                                break;

                            case "CUSTOMERNAME":
                                ar.TextString = "Customer Name: " + customerName;
                                break;

                            case "DRAWINGGENERATIONDATE":
                                string todayDate = DateTime.Now.ToString("dd-MM-yyyy");
                               
                                ar.TextString = "Drawing Generation Date: " + todayDate;
                                break;

                            case "DESIGNEDBY:":
                                ar.TextString = "Designed By: " + designedBy;
                                break;

                            case "CHECKEDBY":
                                ar.TextString = "Checked By: " + checkedBy;
                                break;
                        }
                        // 🔴 Force RED color
                        ar.Color = Teigha.Colors.Color.FromColorIndex(
                                           Teigha.Colors.ColorMethod.ByAci, 1);
                        br.AttributeCollection.AppendAttribute(ar);
                        tr.AddNewlyCreatedDBObject(ar, true);
                       
                    }
                   

                }



                // ---------- CONVERT ATTRIBUTES TO DBTEXT (explode-safe) ----------
                foreach (ObjectId attId in br.AttributeCollection)
                {
                    AttributeReference ar =
                        (AttributeReference)tr.GetObject(attId, OpenMode.ForRead);

                    DBText txt = new DBText();
                    txt.TextString = ar.TextString;
                    txt.Position = ar.Position;
                    txt.Height = ar.Height;
                    txt.Rotation = ar.Rotation;
                    txt.Layer = ar.Layer;
                    txt.Color = ar.Color;

                    ms.AppendEntity(txt);
                    tr.AddNewlyCreatedDBObject(txt, true);
                }

                


                tr.Commit();
            }
        }






        // ------------------------------------------------
        // DYNAMIC PROPERTY UPDATE HELPER
        // ------------------------------------------------
        private static void SetDyn(BlockReference br, string propName, double value)
        {
            
            foreach (DynamicBlockReferenceProperty p in br.DynamicBlockReferencePropertyCollection)
            {
                if (p.PropertyName.Equals(propName, StringComparison.OrdinalIgnoreCase)
                    && !p.ReadOnly)
                {
                    p.Value = value;
                    break;
                }
            }
        }
        private static double ReadDyn(BlockReference br, string propName)
        {
            foreach (DynamicBlockReferenceProperty p in br.DynamicBlockReferencePropertyCollection)
            {
                if (p.PropertyName.Equals(propName, StringComparison.OrdinalIgnoreCase))
                {
                    double result;
                    if (double.TryParse(p.Value.ToString(), out result))
                        return result;
                }
            }
            return 0;
        }
        private static void SetVisibility(BlockReference br, string propName, double front2Value,double cardepth,string Carframetype)
        {
            foreach (DynamicBlockReferenceProperty p in br.DynamicBlockReferencePropertyCollection)
            {
                if (p.PropertyName == propName)
                {
                    if (front2Value<=250)
                        p.Value = "<300";      // exact visibility state name
                    else
                        p.Value = ">300";       // your default state
                }
                if (p.PropertyName == propName)  ///Cabinbottomfrontpanel
                {
                    if (front2Value<=250)
                        p.Value = "withoutslot";      // exact visibility state name
                    else
                        p.Value = "withslot";       // your default state
                }
                if (p.PropertyName != propName) continue;

                if (Carframetype == "Standard Center")
                {
                    p.Value = (cardepth >= 730)
                        ? "Standardcenter(>=730)"
                        : "Standardcenter(<730)";
                }
                else if (Carframetype == "Semi Cantilever")
                {
                    if (cardepth >= 730)
                        p.Value = (front2Value <= 250) ? "withoutslot(semicantilever>=730)" : "withslot(semicantilever>=730)";
                    else
                        p.Value = (front2Value <= 250) ? "withoutslot(semicantilever<730)" : "withslot(semicantilever<730)";
                }


            }
        }

        private static void SetVisibility(BlockReference br, string propName, string choice)
        {
            foreach (DynamicBlockReferenceProperty p in br.DynamicBlockReferencePropertyCollection)
            {
                if (p.PropertyName == propName)
                {
                    p.Value = choice;   // Button visibility 
                    
                }
            }
        }

        public static void SetBlockVisibility(BlockReference br, string visibilityName)
        {
            if (!br.IsDynamicBlock) return;

            DynamicBlockReferencePropertyCollection props =
                br.DynamicBlockReferencePropertyCollection;

            foreach (DynamicBlockReferenceProperty prop in props)
            {
                if (prop.PropertyName.Equals("Visibility8", StringComparison.OrdinalIgnoreCase))
                {
                    prop.Value = visibilityName;
                    break;
                }
            }
        }
        [CommandMethod("TeknixcabinTelescopic")]
        public void RunDynamicRectangleCommand()
        {
            Form1 f = new Form1();
            f.Show();
        }

    }

    public class AutoPurgeStartup : IExtensionApplication
    {
        public void Initialize()
        {
            Document doc = IntelliCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument;
            if (doc == null) return;

            Database db = doc.Database;
            Editor ed = doc.Editor;

            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                while (true)
                {
                    ObjectIdCollection ids = new ObjectIdCollection();
                    db.Purge(ids);

                    if (ids.Count == 0)
                        break;

                    foreach (ObjectId id in ids)
                    {
                        DBObject obj = tr.GetObject(id, OpenMode.ForWrite);
                        obj.Erase();
                    }
                }
                tr.Commit();
            }

            ed.WriteMessage("\n[Teknix] Auto purge done.");
        }

       

        public void Terminate() { }
    }


}
