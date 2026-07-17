using BachNameb3.Model;
using Microsoft.AspNetCore.Components.Routing;
using Microsoft.AspNetCore.Mvc.Diagnostics;
using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;
using System.Data.SqlClient;

namespace BachNameb3.Repo
{
    public class product_repo : IProduct_repo
    {
        private string _connectionstring;
        public product_repo(IConfiguration configuration)
        {
            _connectionstring = configuration.GetConnectionString("defalulconnection");
        }
        public IEnumerable<product> Getmethod()
        {
            List<product> product = new List<product>();
            SqlConnection con = new SqlConnection(_connectionstring);
            string query = "select * from product";
            con.Open();
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                product prod = new product()
                {
                    id = Convert.ToInt32(reader["id"]),
                    name = reader["name"].ToString(),
                    order_id = Convert.ToInt32(reader["order_id"]),
                    location = reader["location"].ToString(),
                    isavailable = Convert.ToBoolean(reader["isavailable"]),
                    price = Convert.ToInt32(reader["price"])
                };

                product.Add(prod);
            }

            return product;
        }
        public product GetbyID(int id)
        {
            product prod = null;
            SqlConnection con = new SqlConnection(_connectionstring);
            string query = "select * from product";
            con.Open();
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                prod = new product()
                {
                    id = Convert.ToInt32(reader["id"]),
                    name = reader["name"].ToString(),
                    order_id = Convert.ToInt32(reader["order_id"]),
                    location = reader["location"].ToString(),
                    isavailable = Convert.ToBoolean(reader["isavailable"]),
                    price = Convert.ToInt32(reader["price"])
                };
            }

            return prod;

        }


        public void Addproduct(product product)
        {
            SqlConnection con = new SqlConnection(_connectionstring);
            string query = "insert into product values(id,name,order_id,location,isavailable,price )" +
                "(@id,@name,@order_id,@location,@isavailable,@price)";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@id", product.id);
            cmd.Parameters.AddWithValue("@name", product.name);
            cmd.Parameters.AddWithValue("@order_id", product.order_id);
            cmd.Parameters.AddWithValue("@location", product.location);
            cmd.Parameters.AddWithValue("@isavailable", product.isavailable);
            cmd.Parameters.AddWithValue("@price", product.price);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
        }
        public void Updateproduct(product product)
        {
            SqlConnection con = new SqlConnection(_connectionstring);
            string query = "update product set id=@id,name=@name,order_id=@order_id,location=@location," +
                "isavailable= @isavailable,price=@price";
            con.Open();
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@id", product.id);
            cmd.Parameters.AddWithValue("@name", product.name);
            cmd.Parameters.AddWithValue("@order_id", product.order_id);
            cmd.Parameters.AddWithValue("@location", product.location);
            cmd.Parameters.AddWithValue("@isavailable", product.isavailable);
            cmd.Parameters.AddWithValue("@price", product.price);
            con.Open();
            cmd.ExecuteNonQuery();
        }
        public void Deleteproduct(int id)
        {
            SqlConnection con = new SqlConnection(_connectionstring);
            string query = "delet from product where id=@id";
            con.Open();
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            con.Close();
        }


    }
}





    