using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TP_laba_2.Models;

namespace TP_laba_2.Controllers
{
    public class FilarmoniaController : Controller
    {
        private static Filarmonia_Model[] artists = new Filarmonia_Model[10];
        private static int nextId = 1;

        // Просмотр
        public ActionResult Index()
        {
            // true - использовать внутренний метод
            // false - использовать внешний метод
            ViewData["UseInternalHelper"] = true;

            return View(artists);
        }

        // Добавление (GET)
        public ActionResult Create()
        {
            return View();
        }

        // Добавление (POST)
        [HttpPost]
        public ActionResult Create(Filarmonia_Model artist)
        {
            // Ищем свободное место в массиве
            for (int i = 0; i < artists.Length; i++)
            {
                if (artists[i] == null)
                {
                    artist.Id = nextId++;
                    artists[i] = artist;
                    break;
                }
            }
            return RedirectToAction("Index");
        }

        // Редактирование (GET)
        public ActionResult Edit(int id)
        {
            Filarmonia_Model artist = null;

            // Ищем артиста с нужным Id
            for (int i = 0; i < artists.Length; i++)
            {
                if (artists[i] != null && artists[i].Id == id)
                {
                    artist = artists[i];
                    break;
                }
            }
            return View(artist);
        }

        // Редактирование (POST)
        [HttpPost]
        public ActionResult Edit(Filarmonia_Model artist)
        {
            // Ищем и обновляем артиста в массиве
            for (int i = 0; i < artists.Length; i++)
            {
                if (artists[i] != null && artists[i].Id == artist.Id)
                {
                    artists[i] = artist;
                    break;
                }
            }
            return RedirectToAction("Index");
        }
    }
}