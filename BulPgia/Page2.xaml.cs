using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace BulPgia
{
    /// <summary>
    /// Interaction logic for Page2.xaml
    /// </summary>
    public partial class Page2 : Page
    {
        Color[] clr = new Color[] { Colors.Aqua, Colors.Red, Colors.Yellow, Colors.Blue, Colors.Brown, Colors.Orange, Colors.Green,Colors.Pink,Colors.Gray, Colors.Purple };
        int size;
        int maxColor;
        int[] secrete;
        int SelectedClr;
        string name;
         

        public Page2(int maxColor, int size, string name)
        {
            InitializeComponent();
            this.size = size;  // כמה בוחרים
            this.maxColor = maxColor;  // מתוך כמה 
            this.secrete = new int[size];//{ 1, 2, 3, 4 };  // fill in random
            this.name=name;

            fillRnd();
            

           
            for (int i = 0; i < maxColor; i++)
            {
                // < Ellipse   Fill = "Black" />
                Ellipse e = new Ellipse (); 
                e.Fill = new SolidColorBrush (clr [i]);
                e.Stroke = new SolidColorBrush(Colors.Black);
                e.Tag  = i;
                e.MouseDown += Ellipse_MouseDown;
                e.Margin = new Thickness(3);
                ElpGrd11.Children.Add (e);  


            }
            for (int i = 0;i < size;i++)
            {
                Ellipse e = new Ellipse();
               e.Stroke = new SolidColorBrush (Colors.Black); 
               e.Fill= new SolidColorBrush (Colors.Transparent);   
                e.MouseDown += E_MouseDown; ;
                e.Margin = new Thickness(3);
                ElpGrd1.Children.Add(e);
            }
        }


        Random rnd = new Random();  
        private void fillRnd()
        {

            for (int i = 0; i < secrete.Length; i++)  // init
                secrete[i] = -1;


            int count = 0;
            while (count < secrete.Length)
            {
                int x = rnd.Next(maxColor);
                if (!IsExist(secrete, x))
                {  secrete[count] =x ;
                    count++;
                }
            }
        }
        //מחזיר אמת אם המספר נמצא במערך ושקר אחרת
        private bool IsExist(int[] arr, int num)
        { bool found = false;
            for(int i = 0; i < arr.Length && !found; i++)
            {
                //  if (arr[i] == num) found = true;
                found =(arr[i] == num) ;
                   
            }
            return found; ;     
        }

        //מחזיר אמת אם המספר נמצא במערך ושקר אחרת
        private bool IsExist(UIElementCollection arr , int num)
        {
            bool found = false;
            for (int i = 0; i < arr.Count && !found; i++)
            {
                //  if (arr[i] == num) found = true;
                found = ((arr[i] as Ellipse).Tag.ToString () == num.ToString ());

            }
            return found; ;
        }

        //public Page2(int size)
        //{
        //    InitializeComponent();
        //   size = this.size;
        //}

        //מ
        private void giveColor_Click(object sender, RoutedEventArgs e)
        {
            int bul = 0;
            int pgia = 0;
            for(int i = 0; i< size; i++)
            {
                if ((secrete[i] ==(int)( ElpGrd1.Children[i] as Ellipse).Tag) )
                {
                    bul++;
                }
                else if(IsExist(ElpGrd1.Children, secrete[i]))
                {
                    pgia++;
                }
            }
            CreateRow(bul, pgia);
            if(bul==secrete.Length)
            {
                GameEnd();
            }

        }
        private void GameEnd()
        {
            MessageBox.Show("You won in " + ScrollStack.Children.Count + " attempts");
            string str = $"INSERT INTO playerbulpgia([Player Name], Attempts, [Time]) VALUES('{this.name}', {ScrollStack.Children.Count}, #{DateTime.Now}#)";
            int rows = DAL.ExecuteNonQuery(str);
            if (rows > 0)//ok
            {
                NavigationService nav = NavigationService.GetNavigationService(this);
                nav.Navigate(new Page3());
            }
            else//err
            { MessageBox.Show("error"); }
        }
        private void CreateRow(int bul, int pgia )
        {
            UniformGrid g = new UniformGrid();
            g.Rows = 1;
            g.Height = 50;

            for (int i = 0; i < ElpGrd1.Children.Count; i++)
            {
                Ellipse ellipse = new Ellipse();
                Ellipse elp = ElpGrd1.Children[i] as Ellipse;
                ellipse.Fill = new SolidColorBrush(clr[(int)elp.Tag]);
                g.Margin = new Thickness(10);

                g.Children.Add(ellipse);

                

            }
            //בול
            TextBlock t1 = new TextBlock();
            t1.HorizontalAlignment= HorizontalAlignment.Right;
            t1.VerticalAlignment= VerticalAlignment.Center;

            t1.Text = bul.ToString();
            g.Children.Add(t1);
            var uri = new Uri("pack://application:,,,/pictures/BUL.png"  );
            var bitmap = new BitmapImage(uri);
            Image img = new Image();
            img.Source = bitmap;
            g.Children.Add(img);
          

            //פגיעה 
         TextBlock t2 = new TextBlock();
            t2.HorizontalAlignment= HorizontalAlignment.Right;
            t2.VerticalAlignment= VerticalAlignment.Center;
          
 
            t2.Text = pgia.ToString();
            g.Children.Add(t2);
            var uri2 = new Uri("pack://application:,,,/pictures/PGIA.png");
            var bitmap2 = new BitmapImage(uri2);
            Image img2 = new Image();
            img2.Source = bitmap2;
            g.Children.Add(img2);
           

            ScrollStack.Children.Add(g);
        }

        private void setColorInHist()
        {
            for (int i = 0; i < size; i++)
            {
                Ellipse elp = new Ellipse();
                Button button = new Button();
                elp.Fill = new SolidColorBrush(clr[i]);
                colorsGrd1.Children.Add(elp);
            }
        }
        private void NewMethod(UniformGrid g, int num, Image pic)
        {
            Image img = new Image();
            img.Source = pic.Source;
            g.Children.Add(img);
            TextBlock t = new TextBlock();
            t.Text = num.ToString();
            t.HorizontalAlignment = HorizontalAlignment.Center;
            t.VerticalAlignment = VerticalAlignment.Center;
            g.Children.Add(t);


        }

       

        private void Ellipse_MouseDown(object sender, MouseButtonEventArgs e)
        {
Ellipse elp = sender as Ellipse;
            SelectedClr =(int) elp.Tag;
        }
        private void E_MouseDown(object sender, MouseButtonEventArgs e)
        {
            Ellipse elp = sender as Ellipse;
            elp.Fill= new SolidColorBrush(clr[SelectedClr]);
            elp.Tag = SelectedClr;
        }

    }
}
