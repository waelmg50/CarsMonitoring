using System.Drawing;

namespace CarsMonitoring
{
    public partial class frmDIsplayImage : frmBase
    {
        public frmDIsplayImage(Image carImage)
        {
            InitializeComponent();
            picbxImage.BackgroundImage = carImage;
        }
    }
}
