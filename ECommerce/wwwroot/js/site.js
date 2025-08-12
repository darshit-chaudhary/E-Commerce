
$(document).ready(function () {

    initProductQty();
CartNotification();
});


function CartNotification()
{
    $.ajax({
        type: "POST",
        url: "/AddToCart/Cart/GetAll",
        success: function (response) {
            $("#cart-notification").html(response.length);
        },
        error: function (xhr, status, error) {
            console.log(xhr.responseText);
        }
    });


}

function showproductdetails(id) 
{    
    $.ajax({
        type: "GET",
        url: "/ProductDetails/Product/GetById",
        data: { Id: id },
        contentType: 'application/json',
        dataType: 'Json',
        success: function (response) {
            debugger
            console.log(response);
            //Binding
            $("#DisplayName").html(response.prod.name);
            $("#DisplayPrice").html(response.prod.price);
            $("#About").html(response.prod.about);
            //$("#Category").html(response.category.name);
            $("#ProductImage img").attr('src', `/ProductImages/${response.prod.image}`);
            if (response.cart == true) {
                $("#ButtonAlreadyAdded").prop('disabled', true);
            }
            else
            {

            }
            $("#modaltoggle").modal('show');
        },
        error: function (xhr, status, error) {
            console.log(xhr.responseText);
        }
    });
}

function GetAddToCart()
{
    debugger
    var imagevalue = $("#ProductImage img").attr('src');
    var cart = {
        ProductName:$("#DisplayName").html(),
        Price: $("#DisplayPrice").html(),
        Quantity: $("#quantity_001").val(),
        Image: imagevalue
    }


    $.ajax({
        type: "POST",
        url: "/AddToCart/Cart/Insert",
        data: { addtocarts: cart },
        success: function (response) {
            $("#modaltoggle").modal('hide');
            window.location.reload();
        },
        error: function (xhr, status, error) {
            console.log(xhr.responseText);
        }
    });

}

function AddToCart()
{
    Calculate();
    $("#modallong").modal('show');
}

/*function Plusminus() 
{
    Calculate();
}
*/

var initProductQty = function () {

    $('.product-qty').each(function () {

        var $el_product = $(this);
        var quantity = 0;

        $el_product.find('.quantity-right-plus').click(function (e) {
            e.preventDefault();
            var quantity = parseInt($el_product.find('.quantity').val());
            $el_product.find('.quantity').val(quantity + 1);
        });

        $el_product.find('.quantity-left-minus').click(function (e) {
            e.preventDefault();
            var quantity = parseInt($el_product.find('.quantity').val());
            if (quantity > 0) {
                $el_product.find('.quantity').val(quantity - 1);
            }
        });

    });

}

function Calculate()
{
    let total = 0;
    document.querySelectorAll('.mini-cart-item').forEach(item => {
        const pricestring = item.querySelector('.product-price').getAttribute('data-price');
        const quantity = item.querySelector('.quantity').value;
        const price = parseFloat(pricestring);
        total=total + price * parseInt(quantity);
    });

    $('#subtotal').html(total);
}


function DeleteCart(id)
{
    debugger
    $.ajax({
        type: "POST",
        url: "/AddToCart/Cart/Delete",
        data: { id: id },
        success: function (response) {
            $("#modallong").modal('hide');
            window.location.reload();
        },
        error: function (xhr, status, error) {
            console.log(xhr.responseText);
        }
    });

}

function ShowProduct() {
    debugger

    const cartitem = [];
    const itemelements = document.querySelectorAll(".mini-cart-item");

    itemelements.forEach(item => {
        debugger
        const productName = item.querySelector(".product-title")?.textContent.trim();
        const quantity = item.querySelector("input.quantity")?.value;
        const price = item.querySelector(".product-price")?.getAttribute('data-price');
        const image = item.querySelector('img')?.src;

        cartitem.push({
            productName,
            quantity: parseInt(quantity, 10),
            price: parseInt(price),
            image
        })
    })

    console.log(cartitem)

    window.location.href = '/AddToCart/Cart/ShowProductDetails?cartdata=' + encodeURIComponent(JSON.stringify(cartitem));

    $.ajax({
        type: "POST",
        url: "/AddToCart/Cart/ShowProductDetails",
        data: { cart: cartitem },
        success: function (response) {
            debugger
        },
        error: function (xhr, status, error) {
            debugger
            console.log(xhr.responseText);
        }
    });
}