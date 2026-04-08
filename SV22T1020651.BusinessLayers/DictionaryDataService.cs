using SV22T1020651.BusinessLayers;
using SV22T1020651.DataLayers.Interfaces;
using SV22T1020651.Models.DataDictionary;

namespace SV22T1020651.BusinessLayers
{
    /// <summary>
    /// Cung cấp các chức năng xử lý dữ liệu liên quan đến từ điển dữ liệu
    /// </summary>
    public static class DictionaryDataService
    {
        private static IDataDictionaryRepository<Province> provinceDB => RepositoryConfiguration.GetProvinces();
        /// <summary>
        /// Lấy danh sách tỉnh thành
        /// </summary>
        /// <returns></returns>
        public static async Task<List<Province>> ListProvincesAsync()
        {
            return await provinceDB.ListAsync();
        }
    }
}
