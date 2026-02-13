
let elems = document.querySelectorAll(".add-to-basket");

elems.forEach(elem => {
    elem.addEventListener("click", function () {

        let WorkId = parseInt(this.getAttribute("data-id"));

        fetch(`home/AddWorkToBasket?id=${WorkId}`, {
            method: 'POST',
            headers: {
                'Accept': 'application/json, text/plain, */*',
                'Content-Type': 'application/json'
            },
        }).then(res => res.json())
            .then(res => {
                document.querySelector(".cart-count").innerText = res;
            });
    })
});
