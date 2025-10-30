using Microsoft.Win32;
using System.Net.Http.Json;

namespace DEDLINECONSOLE
{
    //Требуется реализовать пару контроллеров, небольшую бд

    //Регистрация пользователя:
    //1) POST /api/users/register

    //{
    //  "email": "user@mail.ru",
    //  "password": "password",
    //  "firstName": "Иван",
    //  "lastName": "Иванов",
    //  "dateOfBirth": "1990-05-15",
    //  "phone": "+79898150336",
    //  "info": "Предложение услуг и товаров"
    //}

    //Создание заказа:
    //2) POST /api/orders/new

    //{
    //  "userId": 1,
    //  "items": [
    //    { "productId": 1, "count": 2 }
    //  ],
    //  "shippingAddress": {
    //    "house": "10a",
    //    "street": "Колотушкина",
    //    "city": "Владивосток",
    //    "postalCode": "666666"
    //  },
    //  "paymentMethod": "credit_card"
    //}

    //Добавьте в бд таблицу с какими-нибудь товарами, для проверки работы. По итогу в бд должны быть пользователи, товары и заказы (между товарами и заказами кросс), только дочитайте задание до конца, чтобы понимать, что еще добавить в таблицы.

    //Далее:
    //1. С помощью нового медиатора организовать валидацию команд:
    // 1.1 - при регистрации проверяется наличие всех полей, телефон проверяется на то, что это телефон, email проверяется на корректный email. Дата рождения должна принадлежать совершеннолетнему, у нас товары для взрослых
    // 1.2 - при заказе проверять наличие и существование указанных товаров и существование пользователя
    //2. Добавить новое поведение ClientInfoBehavior, которое будет добавлять к команде информацию в доп свойства: время создания команды, ip-адрес и user-agent клиента. Для этих данных нужно предусмотреть в командах соответствующие свойства.
    //Получение адреса клиента (вообще это не точно, если сервис за прокси, потребуются доп. настройки)
    //var remoteIpAddress = HttpContext.Connection.RemoteIpAddress;
    //string clientIp = remoteIpAddress.ToString();
    //Получение user-agent:
    //var UserAgent = Request.Headers["User-Agent"].ToString();
    //3. Обработка команд конечно через CQRS.

    //Интерфейс не надо, тестировать через Postman!
    //Дедлайн 31.10.25

    //Пример валидации и поведения в принципе есть в самом репозитории медиатораТребуется реализовать пару контроллеров, небольшую бд

    //Регистрация пользователя:
    //1) POST /api/users/register

    //{
    //  "email": "user@mail.ru",
    //  "password": "password",
    //  "firstName": "Иван",
    //  "lastName": "Иванов",
    //  "dateOfBirth": "1990-05-15",
    //  "phone": "+79898150336",
    //  "info": "Предложение услуг и товаров"
    //}

    //Создание заказа:
    //2) POST /api/orders/new

    //{
    //  "userId": 1,
    //  "items": [
    //    { "productId": 1, "count": 2 }
    //  ],
    //  "shippingAddress": {
    //    "house": "10a",
    //    "street": "Колотушкина",
    //    "city": "Владивосток",
    //    "postalCode": "666666"
    //  },
    //  "paymentMethod": "credit_card"
    //}

    //Добавьте в бд таблицу с какими-нибудь товарами, для проверки работы. По итогу в бд должны быть пользователи, товары и заказы (между товарами и заказами кросс), только дочитайте задание до конца, чтобы понимать, что еще добавить в таблицы.

    //Далее:
    //1. С помощью нового медиатора организовать валидацию команд:
    // 1.1 - при регистрации проверяется наличие всех полей, телефон проверяется на то, что это телефон, email проверяется на корректный email. Дата рождения должна принадлежать совершеннолетнему, у нас товары для взрослых
    // 1.2 - при заказе проверять наличие и существование указанных товаров и существование пользователя
    //2. Добавить новое поведение ClientInfoBehavior, которое будет добавлять к команде информацию в доп свойства: время создания команды, ip-адрес и user-agent клиента. Для этих данных нужно предусмотреть в командах соответствующие свойства.
    //Получение адреса клиента (вообще это не точно, если сервис за прокси, потребуются доп. настройки)
    //var remoteIpAddress = HttpContext.Connection.RemoteIpAddress;
    //string clientIp = remoteIpAddress.ToString();
    //Получение user-agent:
    //var UserAgent = Request.Headers["User-Agent"].ToString();
    //3. Обработка команд конечно через CQRS.

    //Интерфейс не надо, тестировать через Postman!
    //Дедлайн 31.10.25

    //Пример валидации и поведения в принципе есть в самом репозитории медиатора
    internal class Program
    {
      
        
        private static readonly HttpClient client = new HttpClient();
        private static readonly string baseUrl = "http://localhost:5083/api/";
        static void Main()
        {
            client.BaseAddress = new Uri(baseUrl);
            //ApplicationsController
            Console.WriteLine("1.Регистрация пользователя");
            Console.WriteLine("2.Создание заказа");
            Console.WriteLine("");
            Console.WriteLine("Введите номер требуемой операции");
            int.TryParse(Console.ReadLine(), out var result);

            switch (result)
            {
                default: Console.WriteLine("неверная операция, введите номер без лишних символов"); break;
                case 1: First(); Console.ReadLine(); break;
                case 2: Second(); Console.ReadLine(); break;
            }
        }

        public static async void First()
        {
        
            Console.WriteLine("Введите email пользователя");
            string email = Console.ReadLine();
            Console.WriteLine("Введите пароль");
            string password = Console.ReadLine();
            Console.WriteLine("Введите имя пользователя");
            string firstName = Console.ReadLine();
            Console.WriteLine("Введите фамилию пользователя");
            string lastName = Console.ReadLine();
            Console.WriteLine("Введите дату рождения пользователя(1990-05-15)");
            DateTime.TryParse(Console.ReadLine(), out DateTime dateOfBirth);
            Console.WriteLine("Введите номер телефона пользователя(79898150336)");
            string phone = Console.ReadLine();
            Console.WriteLine("Введите инфо");
            string info = Console.ReadLine();
          
            var data = await client.GetAsync($"Create/CreateOrder/CreateOrder?email={email}&password={password}&firstName={firstName}&lastName={lastName}&dateOfBerth={dateOfBirth}&phone={phone}&info={info}");//спросить про путь Register/RegisterUser/RegisterUser или просто Register/RegisterUser
            Console.WriteLine("Пользователь зарегистрирован");

        }

        public static async void Second()
        {
          
            Console.WriteLine("Введите айди пользователя");
            int.TryParse(Console.ReadLine(), out int userId);
            Console.WriteLine("Введите айди товара");
            int.TryParse(Console.ReadLine(), out int productId);
            Console.WriteLine("Введите количество товара");
            int.TryParse(Console.ReadLine(), out int productCount);
            Console.WriteLine("Введите метод оплаты");
            string paymentMethod = Console.ReadLine();
            Console.WriteLine("Заполнение адреса доставки");
            Console.WriteLine("Введите номер дома");
            string house = Console.ReadLine();
            Console.WriteLine("Введите название улицы");
            string street = Console.ReadLine(); 
            Console.WriteLine("Введите название города");
            string city = Console.ReadLine();
            Console.WriteLine("Введите почтовый индекс");
            string postalCode = Console.ReadLine();

            var data = await client.GetAsync($"Create/CreateOrder/CreateOrder?userId={userId}&productId={productId}&paymentMethod={paymentMethod}&house={house}&street={street}&city={city}&postalCode={postalCode}"); //спросить про путь Create/CreateOrder/CreateOrder или просто Create/CreateOrder 
            Console.WriteLine("Заказ создан");
        }

    }
}
        