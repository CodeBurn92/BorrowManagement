
document.addEventListener('DOMContentLoaded', function () {
    alert("Call Successfully");
})

async function SaveCustomerData() {
    debugger;
    let CustomerId = document.getElementById('idCustomerId').value;
    let CustomerName = document.getElementById('idCustomerName').value;
    let CustomerAddress = document.getElementById('idCustomerAddress').value;
    let MobileNo = document.getElementById('idMobileNo').value;
    let Email = document.getElementById('idCustomerEmail').value;

    let CustomerBody = {
        CustomerId: Number(CustomerId),
        CustomerName: CustomerName,
        CustomerAddress: CustomerAddress,
        MobileNo: MobileNo,
        Email : Email
    };
    try {
        let Response = await fetch('/Customer/SaveCustomerData', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify(CustomerBody)
        });

        if (!Response.ok) {
            throw new error('')
        };
        debugger;
        const Result = await Response.json();
    } catch (error) {
        console.error(error);
    }
}