using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Navigation;
using System.Windows.Shapes;
using static System.Collections.Specialized.BitVector32;

namespace thuchanh1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {


        private Point Goctoado = new Point(0, 0);


      

        public ObservableCollection<SectionData> Sections { get; set; }
        public class SectionData
        {
            public double rongcot { get; set; }
            public double caocot { get; set; }
            public double lopbaove { get; set; }
            public string tencot { get; set; }
            public double thepdoc { get; set; }
            public double thepdai { get; set; }
            public double soluong { get; set; }
            public double chieudaicot { get; set; }
            public double momen { get; set; }
            public double lucdoc { get; set; }
            public double Asyc { get; set; }
            public string kiemtra { get; set; }
        }
        public MainWindow()
        {
            InitializeComponent();

           

            Sections = new ObservableCollection<SectionData>();
            tietdiencot.ItemsSource = Sections;

        }
        // nhập vào bảng và vẽ
        private void nhap(object sender, RoutedEventArgs e)
        {

            int duongkinhthepcot = int.Parse((duongkinhthepdoc.SelectedItem as ComboBoxItem)?.Content.ToString());

            int duongkinhthepdai = int.Parse((duongkinhdai.SelectedItem as ComboBoxItem)?.Content.ToString());

            int soluongthepX = int.Parse((soluong.SelectedItem as ComboBoxItem)?.Content.ToString());

            string ck = tencaukien.Text;
            double.TryParse(momen.Text, out double M);
            double.TryParse(lucdoc.Text, out double N);
            double.TryParse(cuongdobetong.Text, out double Rb);
            double.TryParse(cuongdocotthep.Text, out double Rs);
            double As;
            double AStt;
            AStt = (3.14 * duongkinhthepcot*duongkinhthepcot) / 4 * soluongthepX;
            string kiemtraAs;
            

            // Lấy giá trị từ TextBox
            if (double.TryParse(chieurongcot.Text, out double b) &&
                double.TryParse(chieucaocot.Text, out double h) &&
                double.TryParse(baove.Text, out double a)&&
                 double.TryParse(chieudaicot.Text, out double l)
                
                )
            {
                // lấy dữ liệu vào các void
                Matcatcot(b, h, a, duongkinhthepcot, duongkinhthepdai, soluongthepX);
                Matdungcot(l, duongkinhthepcot, soluongthepX);
                Tinhtoancot(M, N, l, b, h, a, Rb, Rs, out As);

                if (AStt > As)
                {
                    kiemtraAs = "Đạt";
                }
                else
                {
                    kiemtraAs = "Không đạt";
                }
                    // Thêm dữ liệu vào danh sách và hiển thị trong DataGrid
                    Sections.Add(new SectionData
                    {
                        rongcot = b,
                        caocot = h,
                        lopbaove = a,
                        tencot = ck,
                        thepdoc = duongkinhthepcot,
                        thepdai = duongkinhthepdai,
                        soluong = soluongthepX,
                        chieudaicot = l,
                        momen = M,
                        lucdoc = N,
                        Asyc = As,
                        kiemtra = kiemtraAs
                    });


               

            }
            else
            {
                MessageBox.Show("Please enter valid numbers.", "Input Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        // khai bao tiet dien cot

        private void Matcatcot(double b, double h, double a, double duongkinhthepcot, double duongkinhthepdai, double soluongthepX)
        {

            // xóa hình cũ
            hinhvematcat.Children.Clear();
            // Ve mat cat cot
            
  // Tâm canvas
             double cx = Goctoado.X;
             double cy = Goctoado.Y;

    // căn hình
              double x = cx + b / 2.0;
               double y = cy - h/2 ;
            //ve cot chu nhat
            Point diem1 = new Point(x, y);
            Point diem2 = new Point(x + b, y);
            Point diem3 = new Point(x + b, y + h);
            Point diem4 = new Point(x, y + h);
            Polygon matcatcot = new Polygon();
            matcatcot.Points.Add(diem1);
            matcatcot.Points.Add(diem2);
            matcatcot.Points.Add(diem3);
            matcatcot.Points.Add(diem4);
            matcatcot.StrokeThickness = 2;
            matcatcot.Stroke = Brushes.Black;
            matcatcot.Fill = Brushes.Gray;
            hinhvematcat.Children.Add(matcatcot);


            // Vẽ 1 điểm thép
            EllipseGeometry hinhtronthep = new EllipseGeometry();
            hinhtronthep.Center = new Point(x + a + duongkinhthepdai + duongkinhthepcot / 2, y + a + duongkinhthepdai + duongkinhthepcot / 2);
            hinhtronthep.RadiusX = duongkinhthepcot / 2;
            hinhtronthep.RadiusY = duongkinhthepcot / 2;
            Path thepdoc = new Path();
            thepdoc.Data = hinhtronthep;
            thepdoc.Fill = Brushes.Red;
            thepdoc.Stroke = Brushes.Black;
            hinhvematcat.Children.Add(thepdoc);

            //vẽ một đường nối
            Line duongnoi2 = new Line
            {
                X1 = x + duongkinhthepcot / 2 + a + duongkinhthepdai ,
                Y1 = y + duongkinhthepdai + a + duongkinhthepcot,
                X2 = x + duongkinhthepcot / 2 + a + duongkinhthepdai ,
                Y2 = y + duongkinhthepdai + a + duongkinhthepcot + h/3,
                Stroke = Brushes.Black,
                StrokeThickness = 2
            };
            hinhvematcat.Children.Add(duongnoi2);

            Line duongnoi3 = new Line
            {
                X1 = x + duongkinhthepcot / 2 + a + duongkinhthepdai,
                Y1 = y + duongkinhthepdai + a + duongkinhthepcot+h/3,
                X2 = x + duongkinhthepcot / 2 + a + duongkinhthepdai+b+b/3,
                Y2 = y + duongkinhthepdai + a + duongkinhthepcot + h/3,
                Stroke = Brushes.Black,
                StrokeThickness = 2
            };
            hinhvematcat.Children.Add(duongnoi3);




            // ve nhieu diem thep cach deu nhau
            khoangcachthepdoc = (b - 2 * a - duongkinhthepdai * 2 - duongkinhthepcot) / (soluongthepX - 1);
            for (int i = 1; i < soluongthepX; i++)
            {
                EllipseGeometry hinhtronthep2 = new EllipseGeometry();
                hinhtronthep2.Center = new Point(x + a + duongkinhthepdai + duongkinhthepcot / 2 + khoangcachthepdoc * i, y + a + duongkinhthepdai + duongkinhthepcot / 2);
                hinhtronthep2.RadiusX = duongkinhthepcot / 2;
                hinhtronthep2.RadiusY = duongkinhthepcot / 2;
                Path thepdoc2 = new Path();
                thepdoc2.Data = hinhtronthep2;
                thepdoc2.Fill = Brushes.Red;
                thepdoc2.Stroke = Brushes.Black;
                hinhvematcat.Children.Add(thepdoc2);

                // vẽ nhiều đường nối
                Line duongnoi1 = new Line
                { 
                    X1 = x+ duongkinhthepcot/2+a+duongkinhthepdai+khoangcachthepdoc*i,
                    Y1 = y+duongkinhthepdai+a+duongkinhthepcot,
                    X2 = x + duongkinhthepcot / 2 + a + duongkinhthepdai+khoangcachthepdoc*i,
                    Y2 = y + duongkinhthepdai + a + duongkinhthepcot +h/3,
                    Stroke = Brushes.Black,
                    StrokeThickness = 2
                };
                hinhvematcat.Children.Add(duongnoi1);


            }

            // ve thep phia tren
            EllipseGeometry hinhtronthep3 = new EllipseGeometry();
            hinhtronthep3.Center = new Point(x + a + duongkinhthepdai + duongkinhthepcot / 2, y + h - a - duongkinhthepdai - duongkinhthepcot / 2);
            hinhtronthep3.RadiusX = duongkinhthepcot / 2;
            hinhtronthep3.RadiusY = duongkinhthepcot / 2;
            Path thepdoc3 = new Path();
            thepdoc3.Data = hinhtronthep3;
            thepdoc3.Fill = Brushes.Red;
            thepdoc3.Stroke = Brushes.Black;
            hinhvematcat.Children.Add(thepdoc3);
            khoangcachthepdoc = (b - 2 * a - duongkinhthepdai * 2 - duongkinhthepcot) / (soluongthepX - 1);
            for (int i = 1; i < soluongthepX; i++)
            {
                EllipseGeometry hinhtronthep2 = new EllipseGeometry();
                hinhtronthep2.Center = new Point(x + a + duongkinhthepdai + duongkinhthepcot / 2 + khoangcachthepdoc * i, y + h - a - duongkinhthepdai - duongkinhthepcot / 2);
                hinhtronthep2.RadiusX = duongkinhthepcot / 2;
                hinhtronthep2.RadiusY = duongkinhthepcot / 2;
                Path thepdoc2 = new Path();
                thepdoc2.Data = hinhtronthep2;
                thepdoc2.Fill = Brushes.Red;
                thepdoc2.Stroke = Brushes.Black;
                hinhvematcat.Children.Add(thepdoc2);

            }

            // ve thep dai
            Point diemthep1 = new Point(x + a + duongkinhthepdai, y + a + duongkinhthepcot / 2);
            Point diemthep2 = new Point(x + a + duongkinhthepdai, y + h - a - duongkinhthepcot / 2);
            Polyline thepdai = new Polyline();
            thepdai.Points.Add(diemthep1);
            thepdai.Points.Add(diemthep2);
            thepdai.StrokeThickness = duongkinhthepdai;
            thepdai.Stroke = Brushes.Red;
            hinhvematcat.Children.Add(thepdai);
            Point diemthep3 = new Point(x + b - a - duongkinhthepdai, y + h - a - duongkinhthepcot / 2);
            Point diemthep4 = new Point(x + b - a - duongkinhthepdai, y + a + duongkinhthepcot / 2);
            Polyline thepdai2 = new Polyline();
            thepdai2.Points.Add(diemthep2);
            thepdai2.Points.Add(diemthep3);
            thepdai2.StrokeThickness = duongkinhthepdai;
            thepdai2.Stroke = Brushes.Red;
            hinhvematcat.Children.Add(thepdai2);
            Polyline thepdai3 = new Polyline();
            thepdai3.Points.Add(diemthep3);
            thepdai3.Points.Add(diemthep4);
            thepdai3.StrokeThickness = duongkinhthepdai;
            thepdai3.Stroke = Brushes.Red;
            hinhvematcat.Children.Add(thepdai3);
            Polyline thepdai4 = new Polyline();
            thepdai4.Points.Add(diemthep4);
            thepdai4.Points.Add(diemthep1);
            thepdai4.StrokeThickness = duongkinhthepdai;
            thepdai4.Stroke = Brushes.Red;
            hinhvematcat.Children.Add(thepdai4);
            Point diem5 = new Point(x + a + duongkinhthepdai, y + h - a - duongkinhthepdai - duongkinhthepcot);
            Point diem6 = new Point(x + a + duongkinhthepdai + 15, y + h - a - duongkinhthepdai - duongkinhthepcot - 10);
            Polyline thepdai5 = new Polyline();
            thepdai5.Points.Add(diem5);
            thepdai5.Points.Add(diem6);
            thepdai5.StrokeThickness = duongkinhthepdai;
            thepdai5.Stroke = Brushes.Red;
            hinhvematcat.Children.Add(thepdai5);
            Point diem7 = new Point(x + a + duongkinhthepdai + duongkinhthepcot, y + h - a - duongkinhthepdai);
            Point diem8 = new Point(x + a + duongkinhthepdai + duongkinhthepcot + 10, y + h - a - duongkinhthepdai - duongkinhthepcot - 3);
            Polyline thepdai6 = new Polyline();
            thepdai6.Points.Add(diem7);
            thepdai6.Points.Add(diem8);
            thepdai6.StrokeThickness = duongkinhthepdai;
            thepdai6.Stroke = Brushes.Red;
            hinhvematcat.Children.Add(thepdai6);



            // vẽ dim và chú thích
            //vẽ dim
            Point diemdim1 = new Point(x, y + h + 10);
            Point diemdim2 = new Point(x, y + h + 25);
            Polyline duongdim1 = new Polyline();
            duongdim1.Points.Add(diemdim1);
            duongdim1.Points.Add(diemdim2);
            duongdim1.StrokeThickness = 2;
            duongdim1.Stroke = Brushes.Gray;
            hinhvematcat.Children.Add(duongdim1);
            Point diemdim3 = new Point(x, y + h + 20);
            Point diemdim4 = new Point(x+b, y + h + 20);
            Polyline duongdim2 = new Polyline();
            duongdim2.Points.Add(diemdim3);
            duongdim2.Points.Add(diemdim4);
            duongdim2.StrokeThickness = 2;
            duongdim2.Stroke = Brushes.Gray;
            hinhvematcat.Children.Add(duongdim2);
            Point diemdim5 = new Point(x+b, y + h + 10);
            Point diemdim6 = new Point(x+b, y + h + 25);
            Polyline duongdim3 = new Polyline();
            duongdim3.Points.Add(diemdim5);
            duongdim3.Points.Add(diemdim6);
            duongdim3.StrokeThickness = 2;
            duongdim3.Stroke = Brushes.Gray;
            hinhvematcat.Children.Add(duongdim3);
            Point diemdim13 = new Point(x +5, y+h+25);
            Point diemdim14 = new Point(x -5, y + h+15);
            Polyline duongdim11 = new Polyline();
            duongdim11.Points.Add(diemdim13);
            duongdim11.Points.Add(diemdim14);
            duongdim11.StrokeThickness = 2;
            duongdim11.Stroke = Brushes.Gray;
            hinhvematcat.Children.Add(duongdim11);
            Point diemdim15 = new Point(x +b+ 5, y + h + 25);
            Point diemdim16 = new Point(x +b- 5, y + h + 15);
            Polyline duongdim12 = new Polyline();
            duongdim12.Points.Add(diemdim15);
            duongdim12.Points.Add(diemdim16);
            duongdim12.StrokeThickness = 2;
            duongdim12.Stroke = Brushes.Gray;
            hinhvematcat.Children.Add(duongdim12);
            Point diemdim17 = new Point(x  - 25, y +5);
            Point diemdim18 = new Point(x  - 15, y  - 5);
            Polyline duongdim13 = new Polyline();
            duongdim13.Points.Add(diemdim17);
            duongdim13.Points.Add(diemdim18);
            duongdim13.StrokeThickness = 2;
            duongdim13.Stroke = Brushes.Gray;
            hinhvematcat.Children.Add(duongdim13);
            Point diemdim19 = new Point(x - 25, y+h + 5);
            Point diemdim20 = new Point(x - 15, y+h- 5);
            Polyline duongdim14 = new Polyline();
            duongdim14.Points.Add(diemdim19);
            duongdim14.Points.Add(diemdim20);
            duongdim14.StrokeThickness = 2;
            duongdim14.Stroke = Brushes.Gray;
            hinhvematcat.Children.Add(duongdim14);
            Point diemdim7 = new Point(x-10, y );
            Point diemdim8 = new Point(x-25, y );
            Polyline duongdim4 = new Polyline();
            duongdim4.Points.Add(diemdim7);
            duongdim4.Points.Add(diemdim8);
            duongdim4.StrokeThickness = 2;
            duongdim4.Stroke = Brushes.Gray;
            hinhvematcat.Children.Add(duongdim4);
            Point diemdim9 = new Point(x - 20, y);
            Point diemdim10 = new Point(x-20, y + h );
            Polyline duongdim9 = new Polyline();
            duongdim9.Points.Add(diemdim9);
            duongdim9.Points.Add(diemdim10);
            duongdim9.StrokeThickness = 2;
            duongdim9.Stroke = Brushes.Gray;
            hinhvematcat.Children.Add(duongdim9);
            Point diemdim11 = new Point(x - 10, y+h);
            Point diemdim12 = new Point(x - 25, y + h);
            Polyline duongdim10 = new Polyline();
            duongdim10.Points.Add(diemdim11);
            duongdim10.Points.Add(diemdim12);
            duongdim10.StrokeThickness = 2;
            duongdim10.Stroke = Brushes.Gray;
            hinhvematcat.Children.Add(duongdim10);

            // text ghi kích thước
            TextBlock widthText = new TextBlock
            {
                Text = $"{b} ",
                FontSize = 14,
                Foreground = Brushes.Gray
            };
            Canvas.SetLeft(widthText, x+b/2);
            Canvas.SetTop(widthText, y+h+40);
            hinhvematcat.Children.Add(widthText);
            ScaleTransform flipHorizontal = new ScaleTransform
            {
                ScaleY = -1 // Lật ngang
            };
            widthText.RenderTransform = flipHorizontal;

            TextBlock heightText = new TextBlock
            {
                Text = $"{h} ",
                FontSize = 14,
                Foreground = Brushes.Gray
            };
            Canvas.SetLeft(heightText, x-40);
            Canvas.SetTop(heightText, y+h/2);
            hinhvematcat.Children.Add(heightText);
            TransformGroup transformGroup = new TransformGroup();

            // Thêm phép xoay 90 độ
            RotateTransform rotateTransform = new RotateTransform(90);
            transformGroup.Children.Add(rotateTransform);

            // Thêm phép lật ngang
            ScaleTransform scaleTransform = new ScaleTransform
            {
                ScaleX = -1, // Lật ngang
                ScaleY = 1   // Giữ nguyên chiều dọc
            };
            transformGroup.Children.Add(scaleTransform);

            // Gán TransformGroup vào TextBlock
            heightText.RenderTransform = transformGroup;


            // text ghi số lượng thép
            TextBlock txtduongkinh = new TextBlock
            {
                Text = $"{soluongthepX}Ø{duongkinhthepcot}",
                FontSize = 25,
                Foreground = Brushes.Black
            };
            Canvas.SetLeft(txtduongkinh,x+ b +b/5);
            Canvas.SetTop(txtduongkinh, y+a+ duongkinhthepdai+duongkinhthepcot +h/3+30);
            hinhvematcat.Children.Add(txtduongkinh);
            ScaleTransform flipHorizontal2 = new ScaleTransform
            {
                ScaleY = -1 // Lật ngang
            };
            txtduongkinh.RenderTransform = flipHorizontal2;

        }




        private double khoangcachthepdoc;

       
        private void Matdungcot(double l, double duongkinhthepcot, double soluongthepX)
        {

            //vẽ thép dọc mặt đứng
            double x1 = 86;
            double y1 = 25;
            Point diem1 = new Point(x1, y1-77);
            Point diem2 = new Point(x1, y1 + 250);
            Polyline thepdoc = new Polyline();
            thepdoc.Points.Add(diem1);
            thepdoc.Points.Add(diem2);
            thepdoc.StrokeThickness = 2;
            thepdoc.Stroke = Brushes.Red;
            hinhvecot.Children.Add(thepdoc);
            Point diem3 = new Point(x1 + 35, y1-77);
            Point diem4 = new Point(x1 + 35, y1 + 250);
            Polyline thepdoc1 = new Polyline();
            thepdoc1.Points.Add(diem3);
            thepdoc1.Points.Add(diem4);
            thepdoc1.StrokeThickness = 2;
            thepdoc1.Stroke = Brushes.Red;
            hinhvecot.Children.Add(thepdoc1);

            // duong cat thep
            Point diem5 = new Point(x1, y1 + 90);
            Point diem6 = new Point(x1+5, y1 + 85);
            Polyline thepdoc2 = new Polyline();
            thepdoc2.Points.Add(diem5);
            thepdoc2.Points.Add(diem6);
            thepdoc2.StrokeThickness = 2;
            thepdoc2.Stroke = Brushes.Red;
            hinhvecot.Children.Add(thepdoc2);
            Point diem7 = new Point(x1 + 35, y1 + 90);
            Point diem8 = new Point(x1 + 30, y1 + 85);
            Polyline thepdoc3 = new Polyline();
            thepdoc3.Points.Add(diem7);
            thepdoc3.Points.Add(diem8);
            thepdoc3.StrokeThickness = 2;
            thepdoc3.Stroke = Brushes.Red;
            hinhvecot.Children.Add(thepdoc3);
            Point diem11 = new Point(x1 , y1 + 50);
            Point diem12 = new Point(x1 + 5, y1 + 55);
            Polyline thepdoc4 = new Polyline();
            thepdoc4.Points.Add(diem11);
            thepdoc4.Points.Add(diem12);
            thepdoc4.StrokeThickness = 2;
            thepdoc4.Stroke = Brushes.Red;
            hinhvecot.Children.Add(thepdoc4);
            Point diem13 = new Point(x1+35, y1 + 50);
            Point diem14 = new Point(x1 + 30, y1 + 55);
            Polyline thepdoc5 = new Polyline();
            thepdoc5.Points.Add(diem13);
            thepdoc5.Points.Add(diem14);
            thepdoc5.StrokeThickness = 2;
            thepdoc5.Stroke = Brushes.Red;
            hinhvecot.Children.Add(thepdoc5);
            Point diem15 = new Point(x1 , y1 + 250);
            Point diem16 = new Point(x1 + 5, y1 + 245);
            Polyline thepdoc6 = new Polyline();
            thepdoc6.Points.Add(diem15);
            thepdoc6.Points.Add(diem16);
            thepdoc6.StrokeThickness = 2;
            thepdoc6.Stroke = Brushes.Red;
            hinhvecot.Children.Add(thepdoc6);
            Point diem17 = new Point(x1+30, y1 + 245);
            Point diem18 = new Point(x1 + 35, y1 + 250);
            Polyline thepdoc7 = new Polyline();
            thepdoc7.Points.Add(diem17);
            thepdoc7.Points.Add(diem18);
            thepdoc7.StrokeThickness = 2;
            thepdoc7.Stroke = Brushes.Red;
            hinhvecot.Children.Add(thepdoc7);
            Point diem19 = new Point(x1 , y1 - 77);
            Point diem20 = new Point(x1 + 5, y1 - 72);
            Polyline thepdoc8 = new Polyline();
            thepdoc8.Points.Add(diem19);
            thepdoc8.Points.Add(diem20);
            thepdoc8.StrokeThickness = 2;
            thepdoc8.Stroke = Brushes.Red;
            hinhvecot.Children.Add(thepdoc8);
            Point diem21 = new Point(x1+30, y1 - 72);
            Point diem22 = new Point(x1 + 35, y1 - 77);
            Polyline thepdoc9 = new Polyline();
            thepdoc9.Points.Add(diem21);
            thepdoc9.Points.Add(diem22);
            thepdoc9.StrokeThickness = 2;
            thepdoc9.Stroke = Brushes.Red;
            hinhvecot.Children.Add(thepdoc9);

            //vẽ thép đai mặt đứng
            double x2 = 86;
            double y2 = 30;
            double x3 = 121;
            double y3 = 30;
            double khoangcach = 5;
            int soluong = 8;
            for (int i = 0; i < soluong; i++)
            {
                Line line = new Line
                {
                    X1 = x2,
                    Y1 = y2 + i * khoangcach, // Di chuyển theo trục Y để vẽ song song
                    X2 = x3,
                    Y2 = y3 + i * khoangcach,
                    Stroke = Brushes.Red,
                    StrokeThickness = 2,
                };

                hinhvecot.Children.Add(line);

            }

            double x4 = 86;
            double y4 = 65;
            double x5 = 121;
            double y5 = 65;
            double khoangcach1 = 10;
            int soluong1 = 14;
            for (int i = 0; i < soluong1; i++)
            {
                Line line1 = new Line
                {
                    X1 = x4,
                    Y1 = y4 + i * khoangcach1, // Di chuyển theo trục Y để vẽ song song
                    X2 = x5,
                    Y2 = y5 + i * khoangcach1,
                    Stroke = Brushes.Red,
                    StrokeThickness = 2,
                };

                hinhvecot.Children.Add(line1);

            }
           
            // vẽ dim mặt đứng
            Point diemdim1 = new Point(x1 - 30, y1-5);
            Point diemdim2 = new Point(x1 - 30, y1+178);
            Polyline duongdim1 = new Polyline();
            duongdim1.Points.Add(diemdim1);
            duongdim1.Points.Add(diemdim2);
            duongdim1.StrokeThickness = 2;
            duongdim1.Stroke = Brushes.Gray;
            hinhvecot.Children.Add(duongdim1);
            Point diemdim3 = new Point(x1 - 35, y1 + 5);
            Point diemdim4 = new Point(x1 - 25, y1 - 5);
            Polyline duongdim2 = new Polyline();
            duongdim2.Points.Add(diemdim3);
            duongdim2.Points.Add(diemdim4);
            duongdim2.StrokeThickness = 2;
            duongdim2.Stroke = Brushes.Gray;
            hinhvecot.Children.Add(duongdim2);
            Point diemdim5 = new Point(x1 - 35, y1 + 178);
            Point diemdim6 = new Point(x1 - 25, y1 + 168);
            Polyline duongdim3 = new Polyline();
            duongdim3.Points.Add(diemdim5);
            duongdim3.Points.Add(diemdim6);
            duongdim3.StrokeThickness = 2;
            duongdim3.Stroke = Brushes.Gray;
            hinhvecot.Children.Add(duongdim3);
            Point diemdim7 = new Point(x1 - 35, y1 );
            Point diemdim8 = new Point(x1 , y1 );
            Polyline duongdim4 = new Polyline();
            duongdim4.Points.Add(diemdim7);
            duongdim4.Points.Add(diemdim8);
            duongdim4.StrokeThickness = 2;
            duongdim4.Stroke = Brushes.Gray;
            hinhvecot.Children.Add(duongdim4);
            Point diemdim9 = new Point(x1 - 35, y1+173);
            Point diemdim10 = new Point(x1, y1+173);
            Polyline duongdim5 = new Polyline();
            duongdim5.Points.Add(diemdim9);
            duongdim5.Points.Add(diemdim10);
            duongdim5.StrokeThickness = 2;
            duongdim5.Stroke = Brushes.Gray;
            hinhvecot.Children.Add(duongdim5);


            // ghi chiều dài cột
            TextBlock lengthText = new TextBlock
            {
                Text = $"{l} ",
                FontSize = 14,
                Foreground = Brushes.Gray
            };
            Canvas.SetLeft(lengthText, x1 - 50);
            Canvas.SetTop(lengthText, y1 + 170 / 2);
            hinhvecot.Children.Add(lengthText);
            TransformGroup transformGroup = new TransformGroup();

            // Thêm phép xoay 90 độ
            RotateTransform rotateTransform = new RotateTransform(90);
            transformGroup.Children.Add(rotateTransform);

            // Thêm phép lật ngang
            ScaleTransform scaleTransform = new ScaleTransform
            {
                ScaleX = -1, // Lật ngang
                ScaleY = 1   // Giữ nguyên chiều dọc
            };
            transformGroup.Children.Add(scaleTransform);

            // Gán TransformGroup vào TextBlock
            lengthText.RenderTransform = transformGroup;


            // đường nối ghi thép
            Point diem9 = new Point(x1, y1 + 80);
            Point diem10 = new Point(x1 + 95,y1+80);
            Polyline duongnoi = new Polyline() ;
            duongnoi.Points.Add(diem9);
            duongnoi.Points.Add(diem10);
            duongnoi.StrokeThickness = 2;
            duongnoi.Stroke = Brushes.Black;
            hinhvecot.Children.Add(duongnoi);

            // viết kí hiệu thép
            TextBlock txtduongkinh = new TextBlock
            {
                Text = $"{soluongthepX}Ø{duongkinhthepcot}",
                FontSize = 14,
                Foreground = Brushes.Black
            };
            Canvas.SetLeft(txtduongkinh, x1+70);
            Canvas.SetTop(txtduongkinh, y1+98 );
            hinhvecot.Children.Add(txtduongkinh);
            ScaleTransform flipHorizontal2 = new ScaleTransform
            {
                ScaleY = -1 // Lật ngang
            };
            txtduongkinh.RenderTransform = flipHorizontal2;



           
        }






        // chọn vật liệu nhảy ra textbox
        private void chuyenbetong (object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (betong.SelectedItem is ComboBoxItem selectedItem)
            {
                cuongdobetong.Text = selectedItem.Tag.ToString();
            }    
                
        }
        private void chuyencotthep(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (cotthep.SelectedItem is ComboBoxItem selectedItem)
            {
                cuongdocotthep.Text = selectedItem.Tag.ToString();
            }

        }

        // Tính toán cột
        private void Tinhtoancot(double b,double h,double l, double a, double M, double N,double Rb,double Rs,out double As)
        {
            
            double e1 = M / N;
            double e1a = e1 * 1000;
            double h0 = h - a;
            double ea;
            double e0;
            double Er;
            if (l / 600 > h / 30)
            {
                ea = l / 600;

            }
            else
            { 
                ea = h / 30; 
            }
            if (e1a > ea)
            {
                e0 = e1a;
            }
            else
            {
                e0 = ea;
            }

            double e = 1 * e0 + h / 2 - a;
            double x1 = N*1000 / (Rb * b);
            if (Rs == 350) Er = 0.533;
            else if (Rs == 260) Er = 0.583;
            else Er = 0.5;
            if (x1 < Er * h0)
            {
                if (x1 > 2 * a)
                {
                    As = (N * 1000 * (e + 0.5 * x1 - h0)) / (Rs * (h0 - a));
                }
                else
                {
                    As = (N*1000 * (e - (h0 - 2*a))) / (Rs * (h0 - a));
                }
            }
            else
            {
                double Ast = (N * 1000 * (e + 0.5 * x1 - h0)) / (Rs * (h0 - a));
                double x = (N*1000 + 2 * Rs * Ast * (1 / (1 - Er) - 1) * h0) / (Rb * b * h0 + (2 * Rs * Ast) / (1 - Er));
                As = (N*1000 * e - Rb * b * x * (h0 - 0.5*x)) / (Rs * (h0 - a));
            }
            
           
        }


        private void ZoomSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            // Lấy giá trị từ Slider
            double scale = ZoomSlider.Value;

            // Áp dụng ScaleTransform
            ScaleTransform.ScaleX = scale;
            ScaleTransform.ScaleY = scale;
        }

       
    }
}

