using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ВетеринарнаяАптека
{
    public class ТекущийПользователь
    {
        
            public static int Код_сотрудника { get; set; }
            public static string Фамилия { get; set; }
            public static string Имя { get; set; }
            public static string Отчество { get; set; }
            public static string Логин { get; set; }
            public static string Должность { get; set; }
            public static bool IsAdmin { get; set; }
       
    }
}
