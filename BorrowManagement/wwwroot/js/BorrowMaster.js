
document.addEventListener('DOMContentLoaded', async function () {
    await GetCustomerData();
    await GetBookData();
})

async function GetCustomerData() {
    try {
        let CustomerData = await fetch('/Borrow/GetCustomerData', {
            method: 'GET'
        });
        if (!CustomerData.ok) {
            throw new error('Failed To Fetch Customer Data');
        }
        debugger;
        let Response = await CustomerData.json();
        Response = Response.data;
        debugger;
        if (Response.length > 0) {
            let CustomerName = document.getElementById('idCustomerId');
            let Row = '';
            Row = '<option value ="">--Select Customer--</option>';
            Response.forEach(data => {
                debugger;
                let JsonData = `<option value = ${data.customerId}>${data.customerName}</option>`;
                Row += JsonData;
            });
            CustomerName.innerHTML = Row;
        }
    } catch (error) {
        console.error(error);
    }
}

async function GetBookData() {
    try {
        let Response = await fetch('/Borrow/GetBookData', {
            method: 'GET'
        });
        if (!Response.ok) {
            throw new error('Failes To Fetch Book Data');
        }
        let BookId = document.getElementById('idBookId');
        debugger;
        let BookData = await Response.json();
        BookData = BookData.data;
        let RowData = ''
        if (BookData.length > 0) {
            debugger;
            RowData = '<option value="">--Select Book--</option>';
            BookData.forEach(row => {
                RowData += `<option value = ${row.bookId}>${row.bookName}</option>`
            });
            BookId.innerHTML = RowData;
        }
    } catch (error) {
        console.error(error)
    }
}


async function ReturnBook() {
    debugger;
    let CustomerId = document.getElementById('idCustomerId').value;
    let CheckId = document.getElementById('idstatus').checked ? 1 : 0;
    let BookId = document.getElementById('idBookId').value;

    try {
        if (!CustomerId || !CheckId || !BookId) {
            alert('All Field Are Mendatory');
            return;
        }
        let Response = await fetch(`/Borrow/CheckReturnBook?CustomerId=${CustomerId}&BookId=${BookId}&CheckId=${CheckId}`, {
            method: 'GET',
        });
        if (Response.ok) {
            let ResponseData = await Response.json();
        }
        else {
            console.error('Something Wrong');
        }
    } catch (error) {
        console.error(error);
    }
}