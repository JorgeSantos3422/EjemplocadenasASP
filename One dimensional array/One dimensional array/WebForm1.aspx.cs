using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace One_dimensional_array
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnCreateArray_Click(object sender, EventArgs e)
        {
            // 01 Declarar y cargar el array
            String[] strCategoryArray = new String[5];

            strCategoryArray[0] = "Footwear - Men's";
            strCategoryArray[1] = "Clothing - Men's";
            strCategoryArray[2] = "Racquets";
            strCategoryArray[3] = "Footwear - Women's";
            strCategoryArray[4] = "Clothing - Women's";

            // 02 Guardar el array en Session
            Session["strCategoryArray"] = strCategoryArray;

            // 03 Ir a la siguiente página
            Response.Redirect("CategoryUseArraySessionVariables.aspx");
        }
    }
}