using System.Collections.Generic;
using AMBAR_DINER.Models;
using AMBAR_DINER.Repositories;

namespace AMBAR_DINER.Services
{
    public class IsciService
    {
        private readonly IsciRepository _repository;

        public IsciService()
        {
            _repository = new IsciRepository();
        }
                     
    }
}