using Microsoft.AspNetCore.Mvc;

namespace Grosu_Andrada_lab1.Controllers
{
    public class HomeController1 : Controller
    {
        public string Index()
        {
            return "Bun venit în aplicația mea MVC!";
        }

        public string Hello()
        {
            return "Hello! Ne bucurăm că ne-ai vizitat.";
        }

        public string Detalii(string nume, int varsta)
        {
            return $"Salut {nume}, ai {varsta} de ani.  Informațiile au fost procesate!  ";
        }
    }
}
