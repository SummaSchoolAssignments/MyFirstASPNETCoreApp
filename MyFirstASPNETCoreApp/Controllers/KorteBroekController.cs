using Microsoft.AspNetCore.Mvc;
using MyFirstASPNETCoreApp.Models;
using System.Diagnostics;
using System.Text.Encodings.Web;

namespace MyFirstASPNETCoreApp.Controllers;

public class KorteBroekController : Controller
{
    // 
    // GET: /HelloWorld/
    public string Index(int ID)
    {
        if (ID == 3)
        {
            return "Welkom Nick, jij kunt ALTIJD een korte broek aan";
        } else
        {
            return "Kan ik vandaag een korte broek aan?";
        }
    }
    // 
    // GET: /HelloWorld/Welcome/ 
    public string Weer(int temperatuur, int regenkans = 1)
    {
        if (temperatuur >= 20 && regenkans < 50)
        {
            return "Ja, je kunt vandaag een korte broek aan!";
        }
        else
        {
            return "Nee, je kunt vandaag helaas geen korte broek aan";
        }
    }
}