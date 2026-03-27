$(function () {
    Control.Init();
});


var Control = {
    Init: function () {
        Control.BindingTenantType();
        Control.BindingTenantTypeCategory();
        Control.BindingChief();

        $("#btnBack").off("click").on("click", function () {
            window.location.href = `/Accounting/RAS/MasterSOW`;
        });

        $("#btnSave").off("click").on("click", function () {
            Form.Edit();
        });
    },
    BindingTenantType: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstSOWTenant");

            $("#slTenantType").empty().append("<option></option>");

            response.data.forEach(({ tenantType }) => {
                $("#slTenantType").append(`<option value="${tenantType}">${tenantType}</option>`);
            });

            $("#slTenantType").select2({ placeholder: "Select Tenant Type", width: "100%" });

            const tenantTypeVal = $("#hdnTenantType").val();
            if (tenantTypeVal) {
                $("#slTenantType").val(tenantTypeVal).trigger("change");
            }

        } catch (error) {
            alert(error?.cause?.errors?.[0] || "Failed To Load Tenant Type");
        }
    },
    BindingTenantTypeCategory: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstSOWTenant");

            $("#slTenantTypeCategory").empty().append("<option></option>");

            const distinctCategories = [...new Set(response.data.map(x => x.tenantTypeCategory))];

            distinctCategories.forEach(category => {
                $("#slTenantTypeCategory").append(`<option value="${category}">${category}</option>`);
            });

            $("#slTenantTypeCategory").select2({ placeholder: "Select Tenant Type Category", width: "100%" });
            $("#slTenantTypeCategory").val(null).trigger("change");

            const tenantTypeCategoryVal = $("#hdnTenantTypeCategory").val();
            if (tenantTypeCategoryVal) {
                $("#slTenantTypeCategory").val(tenantTypeCategoryVal).trigger("change");
            }

        } catch (error) {
            alert(error?.cause?.errors?.[0] || "Failed To Load Tenant Type Category");
        }
    },
    BindingChief: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", `/mstEmployee/list-chief`);

            $("#slChief").empty().append("<option></option>");

            response.data.forEach(({ name }) => {
                $("#slChief").append(`<option value="${name}">${name}</option>`);
            });

            $("#slChief").select2({ placeholder: "Select Recommendation Chief", width: "100%" });

            const chiefVal = $("#hdnChief").val();
            if (chiefVal) {
                $("#slChief").val(chiefVal).trigger("change");
            }

        } catch (error) {
            alert(error?.cause?.errors?.[0] || "Failed To Load Recommendation Chief");
        }
    },
}

var Form = {
    Edit: async function () {
        try {
            const result = await Swal.fire({
                title: 'Are you sure?',
                text: "You are about to edit the Master SOW across all tenant type categories. Do you want to proceed?",
                icon: 'warning',
                showCancelButton: true,
                confirmButtonText: 'Yes, Proceed',
                cancelButtonText: 'Cancel',
                reverseButtons: true
            });

            if (result.isConfirmed) {
                const data = {
                    id: $("#hdnId").val() || "",
                    tenantType: $("#slTenantType").val() || "",
                    tenantTypeCategory: $("#slTenantTypeCategory").val() || "",
                    chief: $("#slChief").val() || ""
                };

                const formdata = Helper.JSONToFormData(data);

                const response = await apiCall(
                    "RAS",
                    "/StopAccrue/MasterSOW/Edit",
                    "POST",
                    formdata
                );
                Common.Alert.Success(response.message, function () {
                    window.location.href = `/Accounting/RAS/MasterSOW`;
                });
            }
        } catch (error) {
            Common.Alert.Error(error.message);
        } finally {
        }
    }

};

var Helper = {
    JSONToFormData: function (data) {
        let formData = new FormData();

        if (data.id !== undefined) formData.append("id", data.id);
        if (data.tenantType !== undefined) formData.append("tenantType", data.tenantType);
        if (data.tenantTypeCategory !== undefined) formData.append("tenantTypeCategory", data.tenantTypeCategory);
        if (data.chief !== undefined) formData.append("chief", data.chief);

        return formData;
    }

}
