import React from "react";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import { allSharedComponents } from "../../../../../shared";
import { consolesActions } from "../../../Redux/Actions";

//You can extract any shared component needed from here.
const { MultiSelectTabComponent } = allSharedComponents;

const LocationTab = (props) => {
  //Used for translation of key words.
  const { t } = useTranslation("common");

  const gridConfiguration = {
    actionColumn: true,
    edit: false,
    delete: true,
    view: false,
    checkboxColumn: false,
  };

  const multiSelectGridConfiguration = {
    actionColumn: false,
    edit: false,
    delete: false,
    view: false,
    checkboxColumn: true,
    filter: true,
  };

  const tableHeaders = [
    {
      Header: t("locations_country_name"),
      accessor: "countryName",
    },
    {
      Header: t("locations_city_name"),
      accessor: "cityName",
    },
    {
      Header: t("locations_street_name"),
      accessor: "streetName",
    },
    {
      Header: t("locations_street_number"),
      accessor: "streetNumber",
    },
    {
      Header: t("locations_post_code"),
      accessor: "postCode",
    },
  ];

  const elementPrivilegesKeys = {
    btnAdd: "btn_add_location",
    btnDelete: "btn_delete_location",
    grid: "grid_locations",
  };

  return (
    <>
      <MultiSelectTabComponent
        tableHeaders={[...tableHeaders]}
        gridConfiguration={gridConfiguration}
        multiSelectGridConfiguration={multiSelectGridConfiguration}
        headerTitle="locations"
        elementPrivilegesKeys={elementPrivilegesKeys}
        toastMessage="please_select_location"
        gridData={props.consolesLocations}
        gridAllData={props.allLocation}
        setGridData={props.setConsolesLocations}
        isDisabled={props.model.disabled}
      />
    </>
  );
};
// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => ({
  allLocation: state.location.allLocation,
  consolesLocations: state.consoles.consolesLocations,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  setConsolesLocations: (data) =>
    dispatch(consolesActions.setConsolesLocations(data)),
});

// mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(LocationTab);
