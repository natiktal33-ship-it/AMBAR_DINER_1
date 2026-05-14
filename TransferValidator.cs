using System;
using AMBAR_DINER.Models;

namespace AMBAR_DINER.Services
{
    /// <summary>
    /// Валидация всех правил для Transfer операции
    /// Отделена от UI и бизнес-логики - только проверки
    /// </summary>
    public class TransferValidator
    {
        /// <summary>
        /// Проверить корректность данных Transfer перед добавлением
        /// </summary>
        public void ValidateNewTransfer(TransferModel model)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model), "Transfer modeli null ola bilməz");

            ValidateFilialId(model.FilialId);
            ValidateMehsulId(model.MehsulId);
            ValidateMiqdar(model.Miqdar);
            ValidateAlisQiymeti(model.AlisQiymeti);
            ValidateSatisQiymeti(model.SatisQiymeti);
            ValidateTarixi(model.Tarixi);
        }

        /// <summary>
        /// Проверить что филиал выбран
        /// </summary>
        public void ValidateFilialId(int filialId)
        {
            if (filialId <= 0)
                throw new ArgumentException("Filial seçilməlidir", nameof(filialId));
        }

        /// <summary>
        /// Проверить что товар выбран
        /// </summary>
        public void ValidateMehsulId(int mehsulId)
        {
            if (mehsulId <= 0)
                throw new ArgumentException("Məhsul seçilməlidir", nameof(mehsulId));
        }

        /// <summary>
        /// Проверить что количество > 0
        /// </summary>
        public void ValidateMiqdar(decimal miqdar)
        {
            if (miqdar <= 0)
                throw new ArgumentException("Miqdar 0-dan böyük olmalıdır", nameof(miqdar));

            if (miqdar > 1000000) // разумный максимум
                throw new ArgumentException("Miqdar həddindən artıqdır", nameof(miqdar));
        }

        /// <summary>
        /// Проверить что закупочная цена >= 0
        /// </summary>
        public void ValidateAlisQiymeti(decimal alisQiymeti)
        {
            if (alisQiymeti < 0)
                throw new ArgumentException("Alış qiyməti mənfi ola bilməz", nameof(alisQiymeti));

            if (alisQiymeti > 1000000) // разумный максимум
                throw new ArgumentException("Alış qiyməti həddindən artıqdır", nameof(alisQiymeti));
        }

        /// <summary>
        /// Проверить что цена продажи > 0
        /// </summary>
        public void ValidateSatisQiymeti(decimal satisQiymeti)
        {
            if (satisQiymeti <= 0)
                throw new ArgumentException("Satış qiyməti 0-dan böyük olmalıdır", nameof(satisQiymeti));

            if (satisQiymeti > 1000000) // разумный максимум
                throw new ArgumentException("Satış qiyməti həddindən artıqdır", nameof(satisQiymeti));
        }

        /// <summary>
        /// Проверить что дата не в будущем
        /// </summary>
        public void ValidateTarixi(DateTime tarixi)
        {
            if (tarixi > DateTime.Now)
                throw new ArgumentException("Tarix gələcəkdə ola bilməz", nameof(tarixi));

            // Разумная проверка что дата не слишком старая (5 лет назад)
            if (tarixi < DateTime.Now.AddYears(-5))
                throw new ArgumentException("Tarix çox əvvəldən seçilmişdir", nameof(tarixi));
        }

        /// <summary>
        /// Проверить что остаток достаточен для операции
        /// </summary>
        public void ValidateStockAvailable(decimal currentStock, decimal requiredQuantity)
        {
            if (currentStock < requiredQuantity)
                throw new InvalidOperationException(
                    $"Anbarda kifayət qədər məhsul yoxdur. " +
                    $"Qalan: {currentStock}, Tələb: {requiredQuantity}");
        }
    }
}
