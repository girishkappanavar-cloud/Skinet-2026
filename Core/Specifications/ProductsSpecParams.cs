
namespace Core.Specifications
{
    public class ProductsSpecParams
    {
        
        private const  int maxPageSize = 50;
        public  int pageIndex {get;set;} = 1;
        private int _pageSize = 6;
        
        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = (value > maxPageSize) ? maxPageSize : value;
        }






        private List<string> _brands=[];// assigned to empty list to avoid null reference exception

        public List<string> Brands
        {
            get => _brands; //types = boards, gloves
            set
            {
                _brands = value.SelectMany(x=> x.Split(',',StringSplitOptions.RemoveEmptyEntries)).ToList();
            }
        }

        private List<string> _types=[];// assigned to empty list to avoid null reference exception

        public List<string> Types
        {
            get => _types; //types = boards, gloves
            set
            {
                _types  = value.SelectMany(x=> x.Split(',',StringSplitOptions.RemoveEmptyEntries)).ToList();
            }
        }

        public string? Sort {get; set;} 

        // for searching of product logic

           private string?  _search;
           public string  Search
           {
            get => _search ?? ""; // we will get the search or just empty string if search is null, so that we can avoid null reference exception
            set => _search = value.ToLower();
           }
           
    }
        
}