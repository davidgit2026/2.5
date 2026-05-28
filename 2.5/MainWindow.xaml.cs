using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using static _2._5.MainWindow;

namespace _2._5
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        public class Product
        {
            public int Id { get; set; }
            public string Name { get; set; } = "";
            public decimal Price { get; set; }
            public string Category { get; set; } = "";
        }
        public class Category
        {
            public string Name { get; set; } = "";
        }
        public interface IProductService
        {
            List<Product> GetAll();
            List<Product> FilterByCategory(string category);
            List<Product> SearchByName(string query);
            void AddProduct(Product product);
            void DeleteProduct(int id);
        }
        public interface IStorage
        {
            void Save(List<Product> products);
            List<Product> Load();
        }
        public class Relaycommand : ICommand
        {
            private readonly Action _execute;
            private readonly Func<bool> _canexecute;

            public Relaycommand(Action execute, Func<bool> canexecute = null)
            {
                _execute = execute;
                _canexecute = canexecute;
            }
            public bool CanExecute(object parameter) => _canexecute == null || _canexecute();
            public void Execute(object parameter) => _execute();
            public event EventHandler CanExecuteChanged;
        }
        public class Productlistviewmodel
        {
            private readonly IProductService _productservice;
            public ObservableCollection<Product> Products { get; set; }
            public Relaycommand Loadcommand { get; }
            public Productlistviewmodel(IProductService productService)
            {
                _productservice = productService;
                Loadcommand = new Relaycommand(Loadproducts);
            }
            private void Loadproducts()
            {
                var list = _productservice.GetAll();
                Products = new ObservableCollection<Product>(list);
            }
        }
    }
}