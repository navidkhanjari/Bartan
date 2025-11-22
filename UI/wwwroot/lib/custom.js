$(window).on('load', function () {
    $.ajax({
        type: 'post',
        url: '/Account/GetBasketDetails',
        success: function (result) {
            if (result.status == "success") {
                result.basket.map((i) => {
                    $("#basket-dropdown-items").append(`
                            <a href="/product/${i.itemSlug}" class="d-flex align-items-center">
								<img src="https://nakstore.ir/images/products/origin/${i.imageName}" class="shadow rounded" style="max-height: 64px;" alt="">
								<div class="flex-1 text-start ms-3">
									<h6 class="text-dark mb-0">${i.itemName}</h6>
                                    <p class="text-muted mb-0">${splitNumber(i.itemPrice)} | ${i.itemCount} عدد</p>
								</div>
								<h6 class="text-dark mb-0">${splitNumber(i.sumPrice)} تومان</h6>
							</a>
                        `);
                });

                $("#sumOrderPrice").html(`${result.orderSum} تومان`); 
            }
        }
    });
});

function splitNumber(value) {
    return value.toString().replace(/\B(?=(\d{3})+(?!\d))/g, ",");
}