using BachNameb3.Model;

namespace BachNameb3.Repo
{
    public interface IProduct_repo
    {
        IEnumerable<product> Getmethod();
        product GetbyID(int id);
        void Addproduct(product product);
        void Updateproduct (product product);
        void Deleteproduct(int id);
    }
}
