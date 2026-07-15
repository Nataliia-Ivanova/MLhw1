using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.ML;
using MLhw1.Models;

namespace MLhw1.Controllers
{
    public class HomeController : Controller
    {
        private readonly PredictionEnginePool<HeartDisease.ModelInput, HeartDisease.ModelOutput> _predictionEnginePool;
        public HomeController(PredictionEnginePool<HeartDisease.ModelInput, HeartDisease.ModelOutput> predictionEnginePool)
        {
            _predictionEnginePool = predictionEnginePool;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new HeartPredictionViewModel());
        }

        [HttpPost]
        public IActionResult Predict(HeartPredictionViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("Index", model);
            }

            var input = new HeartDisease.ModelInput
            {
                Age = model.Age,
                Sex = model.Sex,
                Cp = model.Cp,
                Trestbps = model.Trestbps,
                Chol = model.Chol,
                Fbs = model.Fbs,
                Restecg = model.Restecg,
                Thalach = model.Thalach,
                Exang = model.Exang,
                Oldpeak = model.Oldpeak,
                Slope = model.Slope,
                Ca = model.Ca,
                Thal = model.Thal
            };

            var prediction = _predictionEnginePool.Predict(input);

            if (prediction.PredictedLabel == 0)
            {
                ViewBag.Result = "УВАГА! Виявлено підвищений ризик серцево-судинних захворювань.";
                ViewBag.AlertClass = "danger";
            }
            else
            {
                ViewBag.Result = "ЧУДОВО! Ризику серцево-судинних захворювань не виявлено.";
                ViewBag.AlertClass = "success";
            }

            return View("Index", model);
        }
    }
}