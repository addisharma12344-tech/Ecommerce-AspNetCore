<script>
    docmument.getElementById("addressDropdown").addEventListener("change",function(){
        var selected =this.options[this.selectedIndex];
    document.getElementById("Name").value = selected.getAttribute("data-name")||"";
    document.getElementById("Phone-Number").value = selected.getAttribute("data-mobile")||"";
    document.getElementById("Street-Address").value = selected.getAttribute("data-address")||"";
    document.getElementById("City").value = selected.getAttribute("data-city")||"";
    document.getElementById("State").value = selected.getAttribute("data-state")||"";
    document.getElementById("PostalCode") = selected.getAttribute("data-pincode")||"";
    });
</script>s