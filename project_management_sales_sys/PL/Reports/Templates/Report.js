// ======================================
// Report General Scripts
// ======================================


function FormatNumbers()
{
    let numbers =
    document.querySelectorAll(".number");


    numbers.forEach(function(item)
    {
        let value =
        parseFloat(item.innerHTML);


        if(!isNaN(value))
        {
            item.innerHTML =
            value.toLocaleString();
        }

    });

}



function AddTableClasses()
{

    let tables =
    document.querySelectorAll("table");


    tables.forEach(function(table)
    {

        table.classList.add("report-table");

    });

}



function PrepareReport()
{

    FormatNumbers();

    AddTableClasses();

}



window.onload=function(){


if(document.getElementById('salesChart'))
{

new Chart(
document.getElementById('salesChart'),
{

type:'line',

data:
{

labels:
window.salesDates,


datasets:
[

{

label:'المبيعات',

data:
window.salesValues,

borderWidth:2

}

]

},


options:
{

responsive:true

}

});


}



if(document.getElementById('paymentChart'))
{


new Chart(
document.getElementById('paymentChart'),
{


type:'pie',

data:
{


labels:
window.paymentLabels,


datasets:
[

{

data:
window.paymentValues

}

]

}

});


}



}

