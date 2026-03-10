async function SaveBookMaster() {
    let BookId = document.getElementById('idBookId').value;
    let BookName = document.getElementById('idBookName').value;
    let BookCount = document.getElementById('idBookCount').value;
    let BookPrice = document.getElementById('idBookPrice').value;

    if (!BookName || !BookCount || !BookPrice) {
        alert('Fields Are Mendatory');
        return;
    }

    let BookBody = {
        BookId: BookId,
        BookName: BookName,
        BookCount: Number(BookCount),
        BookPrice: Number(BookPrice)
    };

    try {
        let FetchResponse = await fetch('/Book/SaveBookData', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify(BookBody)
        });

        if (!FetchResponse.ok) {
            throw new error('');
        }

        let Result = await FetchResponse.json();
    } catch (error) {
        console.error(error);
    }
}