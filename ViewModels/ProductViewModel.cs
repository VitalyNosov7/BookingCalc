using BookingCalc.Commands;
using BookingCalc.DataBase;
using BookingCalc.Models;
using BookingCalc.ViewModels.Base;
using BookingCalc.Views.Interfaces;
using BookingCalc.Views.Services;
using System.Collections.ObjectModel;
using System.Windows;

namespace BookingCalc.ViewModels
{
   public class ProductViewModel : ViewModelBase
    {
        public ProductViewModel(IDialogService dialogService)
        {
           ExtractDataProductFromDBCommand.Execute(null!);
            _dialogService = dialogService;
           // LoadingListsFromDatabase();
        }

        // Взаимодействие с диалоговыми окнами
        private readonly IDialogService _dialogService;

        private OpenWindowsCommands _openWindowsCommands = new OpenWindowsCommands(new WindowManager());

        public OpenWindowsCommands OpenWindowsCommands
        {
            get { return _openWindowsCommands; }
            set { _openWindowsCommands = value; }
        }

        /// <summary>Список товаров</summary>
        private ObservableCollection<Product> _productList = new ObservableCollection<Product>();
        /// <summary>Список товаров</summary>
        public ObservableCollection<Product> ProductList
        {
            get { return _productList; }
            set => Set(ref _productList, value);
        }

        /// <summary>Выбранный товар</summary>
        private Product _selectedProduct = null!;
        /// <summary>Выбранный товар</summary>
        public Product SelectedProduct
        {
            get { return _selectedProduct!; }
            set
            {
                Set(ref _selectedProduct, value);
                FillPropertyProduct();
            }
        }

        /// <summary>Заполнить свойства выбранного товара</summary>
        private void FillPropertyProduct()
        {
            if (SelectedProduct != null)
            {
                ProductID = SelectedProduct.ProductID;
                ProductName = SelectedProduct.ProductName;
                ProductPrice = SelectedProduct.ProductPrice;
                PriceEffectiveDate = SelectedProduct.PriceEffectiveDate;
                StartDatePeriodPrice = SelectedProduct.StartDatePeriodPrice;
                EndDatePeriodPrice = SelectedProduct.EndDatePeriodPrice;
            }
            else
            {
                return;
            }
        }

        /// <summary>Идентификатор товара</summary>
        private Int32 _productID;
        /// <summary>Идентификатор товара</summary>
        public Int32 ProductID
        {
            get { return _productID; }
            set => Set(ref _productID, value);
        }

        /// <summary>Наименование товара</summary>
        private String _productName = String.Empty;
        /// <summary>Наименование товара</summary>
        public String ProductName
        {
            get { return _productName; }
            set => Set(ref _productName, value);
        }

        /// <summary>Стоимость товара</summary>
        private Decimal _productPrice;
        /// <summary>Стоимость товара</summary>
		public Decimal ProductPrice
        {
            get { return _productPrice; }
            set => Set(ref _productPrice, value);
        }


        /// <summary>Дата начала периода стоимости товара</summary>
        private DateTime _startDatePeriodPrice = default;
        /// <summary>Дата начала периода стоимости товара</summary>
        public DateTime StartDatePeriodPrice
        {
            get { return _startDatePeriodPrice; }
            set => Set(ref _startDatePeriodPrice, value);
        }

        /// <summary>Дата окончания периода стоимости товара</summary>
        private DateTime _endDatePeriodPrice = default;
        /// <summary>Дата окончания периода стоимости товара</summary>
        public DateTime EndDatePeriodPrice
        {
            get { return _endDatePeriodPrice; }
            set => Set(ref _endDatePeriodPrice, value);
        }

        /// <summary>Дата вступления цены в силу</summary>
        private DateTime _priceEffectiveDate = DateTime.Now;
        /// <summary>Дата вступления цены в силу</summary>
        public DateTime PriceEffectiveDate
        {
            get { return _priceEffectiveDate; }
            set => Set(ref _priceEffectiveDate, value);
        }

        #region КОМАНДЫ

        // Получение данных о товарах из базы данных
        private RelayCommand? _extractDataProductFromDBCommand;
        // Получение данных о товарах из базы данных
        public RelayCommand ExtractDataProductFromDBCommand
        {
            get
            {
                return _extractDataProductFromDBCommand ??
                  (_extractDataProductFromDBCommand = new RelayCommand(obj =>
                  {
                      using (ApplicationContext db = new ApplicationContext())
                      {
                          List<Product> productList = db.Products.ToList();
                          ProductList.Clear();
                          foreach (Product product in productList)
                          {
                              Product? foundProduct = db.Products.Find(product.ProductID);
                              if (foundProduct != null)
                              {
                                  Product createdNewProduct = new Product
                                  {                                    
                                      ProductID = foundProduct.ProductID,
                                      ProductName = foundProduct.ProductName,
                                      ProductPrice = foundProduct.ProductPrice,
                                      PriceEffectiveDate = foundProduct.PriceEffectiveDate,
                                      StartDatePeriodPrice = foundProduct.StartDatePeriodPrice,
                                      EndDatePeriodPrice = foundProduct.EndDatePeriodPrice
                                  };

                                  ProductList.Add(createdNewProduct);
                              }
                              else
                              {
                                  MessageBox.Show("Данные о продуктах не найдены в базе данных!");
                                  return;
                              }

                          }

                          //SelectedSanatorium = null!;
                          //ClearPropertySanatorium();
                      }

                  }));
            }
        }

        // Добавление данных о товаре из базу данных
        private RelayCommand? _addProductToDBCommand;
        // Добавление данных о товаре из базу данных
        public RelayCommand AddProductToDBCommand
        {
            get
            {
                return _addProductToDBCommand ??
                  (_addProductToDBCommand = new RelayCommand(obj =>
                  {
                      using (ApplicationContext db = new ApplicationContext())
                      {
                          Product newProduct = CreateNewProduct();
                          db.Products.Add(newProduct);
                          db.SaveChanges();

                          // TODO: Подумать как еще можно обновлять данные
                          ExtractDataProductFromDBCommand.Execute(null!);
                      }
                  }));
            }
        }

        private Product CreateNewProduct()
        {
            Product createdNewProduct = new Product { ProductName = ProductName, ProductPrice = ProductPrice, PriceEffectiveDate = PriceEffectiveDate, StartDatePeriodPrice = StartDatePeriodPrice, EndDatePeriodPrice = EndDatePeriodPrice};
            return createdNewProduct;
        }


        // Редактирование данных о товарах в базе данных
        private RelayCommand? _editProductToDBCommand;
        // Редактирование данных о товарах в базе данных
        public RelayCommand EditProductToDBCommand
        {
            get
            {
                return _editProductToDBCommand ??
                  (_editProductToDBCommand = new RelayCommand(obj =>
                  {
                      using (ApplicationContext db = new ApplicationContext())
                      {
                          if (SelectedProduct != null)
                          {
                              Product? selectedProduct = SelectedProduct;
                              Product editedProduct = CreateNewProduct();
                              Product? foundEditedProduct = db.Products.Find(selectedProduct.ProductID);

                              if (foundEditedProduct != null)
                              {
                                  bool? confirmed = _dialogService.Confirm("Подтверждение редактирования", $"Вы действительно хотите редактировать дынне продукты c ID «{foundEditedProduct.ProductID}» - «{foundEditedProduct.ProductName}»?");

                                  if (confirmed == true) // Если подтверждаем редактирования
                                  {
                                      // TODO: Подумать как можно сдклать валидатор
                                      if (foundEditedProduct.ProductName != editedProduct.ProductName)
                                      { foundEditedProduct.ProductName = editedProduct.ProductName; }
                                      if (foundEditedProduct.ProductPrice != editedProduct.ProductPrice)
                                      { foundEditedProduct.ProductPrice = editedProduct.ProductPrice; }

                                      db.SaveChanges();

                                      // TODO: Подумать как еще можно обновлять данные
                                      ExtractDataProductFromDBCommand.Execute(null!);
                                  }
                                  else { return; } // Если не подтверждаем редактирования
                              }
                          }
                          else
                          {
                              MessageBox.Show("Необходимо выбрать товар из списка");
                              return;
                          }
                      }
                  }));
            }
        }



        // Удаление товара из базы данных
        private RelayCommand? _deleteProductToDBCommand;
        // Удаление товара из базы данных
        public RelayCommand DeleteProductToDBCommand
        {
            get
            {
                return _deleteProductToDBCommand ??
                  (_deleteProductToDBCommand = new RelayCommand(obj =>
                  {
                      using (ApplicationContext db = new ApplicationContext())
                      {
                          if (SelectedProduct != null)
                          {
                              Product selectedProduct = SelectedProduct;
                              Product? foundDeletedProduct = db.Products.Find(selectedProduct.ProductID);
                              if (foundDeletedProduct != null)
                              {
                                  bool? confirmed = _dialogService.Confirm("Подтверждение удаления", $"Вы действительно хотите удалить товар c ID «{foundDeletedProduct.ProductID}» -  «{foundDeletedProduct.ProductName}»?");

                                  if (confirmed == true) // Если подтверждаем удаление
                                  {
                                      db.Products.Remove(foundDeletedProduct!);
                                      db.SaveChanges();

                                      // TODO: Подумать как еще можно обновлять данные
                                      ExtractDataProductFromDBCommand.Execute(null!);
                                  }
                                  else { return; } // Если не подтверждаем удаление
                              }
                          }
                          else
                          {
                              MessageBox.Show("Необходимо выбрать товар из списка");
                              return;
                          }
                      }

                  }));
            }
        }

        // Снять выделение товара
        private RelayCommand? _deselectProductCommand;
        // Снять выделение товара
        public RelayCommand DeselectProductCommand
        {
            get
            {
                return _deselectProductCommand ??
                  (_deselectProductCommand = new RelayCommand(obj =>
                  {

                      SelectedProduct = null!;
                      ClearPropertyProduct();

                  }));
            }
        }

        // Обновление данных о товарах из базы данных
        private RelayCommand? _updateDataProductFromDBCommand;
        // Обновление данных о товарах из базы данных
        public RelayCommand UpdateDataProductFromDBCommand
        {
            get
            {
                return _updateDataProductFromDBCommand ??
                  (_updateDataProductFromDBCommand = new RelayCommand(obj =>
                  {
                      ExtractDataProductFromDBCommand.Execute(null!);
                  }));
            }
        }


        /// <summary>Очистить свойства товара</summary>
        private void ClearPropertyProduct()
        {          
            ProductID = default;
            ProductName = String.Empty;
            ProductPrice = default;
            //PriceEffectiveDate = DateTime.Now;
            //StartDatePeriodPrice = DateTime.Now;
            //EndDatePeriodPrice = DateTime.Now;
        }


        //// Снять выделение прайса
        //private RelayCommand? _deselectPriceBookingCommand;
        //// Снять выделение прайса
        //public RelayCommand DeselectPriceBookingCommand
        //{
        //    get
        //    {
        //        return _deselectPriceBookingCommand ??
        //          (_deselectPriceBookingCommand = new RelayCommand(obj =>
        //          {

        //              SelectedPriceBooking = null!;
        //              ClearPropertyPriceBooking();

        //          }));
        //    }
        //}

        //// Обновление данных о прайсах из базы данных
        //private RelayCommand? _updateDataPriceBookingFromDBCommand;
        //// Обновление данных о прайсах из базы данных
        //public RelayCommand UpdateDataPriceBookingFromDBCommand
        //{
        //    get
        //    {
        //        return _updateDataPriceBookingFromDBCommand ??
        //          (_updateDataPriceBookingFromDBCommand = new RelayCommand(obj =>
        //          {
        //              ExtractDataPriceBookingFromDBCommand.Execute(null!);
        //          }));
        //    }
        //}

        #endregion КОМАНДЫ

    }
}
