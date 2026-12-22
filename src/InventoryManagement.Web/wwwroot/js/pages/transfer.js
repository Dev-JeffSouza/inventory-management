
const selectProd = document.getElementById("slc-product");
const txtUnd = document.getElementById("txt-und");

selectProd?.addEventListener('change', () => {
    const selected = selectProd.selectedOptions[0];
    txtUnd.value = selected?.dataset.vol ?? '';
})