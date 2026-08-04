import React from "react";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import ChevronLeftIcon from "mdi-react/ChevronLeftIcon";
import ChevronRightIcon from "mdi-react/ChevronRightIcon";
import { Container, Row, Col, Button } from "reactstrap";
import { allSharedComponents } from "../../../../../shared";
import { contactsActions } from "../../../Redux/Actions";

//You can extract any shared component needed from here.
const { MultiSelectTabComponent } = allSharedComponents;

const LocationsTab = (props) => {
  const { t } = useTranslation("common");

  const gridConfiguration = {
    edit: false,
    view: false,
    delete: true,
    actionColumn: true,
    checkboxColumn: false,
  };

  const multiSelectGridConfiguration = {
    edit: false,
    view: false,
    filter: true,
    delete: false,
    actionColumn: false,
    checkboxColumn: true,
  };

  const tableHeaders = [
    {
      Header: "locations_country_name",
      accessor: "countryName",
    },
    {
      Header: "locations_city_name",
      accessor: "cityName",
    },
    {
      Header: "locations_street_name",
      accessor: "streetName",
    },
    {
      Header: "locations_street_number",
      accessor: "streetNumber",
    },
    {
      Header: "locations_post_code",
      accessor: "postCode",
    },
  ];

  const elementPrivilegesKeys = {
    grid: "grid_locations",
    btnAdd: "btn_add_location",
    btnDelete: "btn_delete_location",
  };

  return (
    <Container>
      <Row>
        <Col>
          <div className="tab__height tabs__table">
            <MultiSelectTabComponent
              headerTitle="locations"
              toastMessage="please_select_location"
              tableHeaders={[...tableHeaders]}
              gridConfiguration={gridConfiguration}
              elementPrivilegesKeys={elementPrivilegesKeys}
              multiSelectGridConfiguration={multiSelectGridConfiguration}
              gridData={props.locations}
              gridAllData={props.allLocation}
              setGridData={props.setAssociatedLocations}
              isDisabled={props.model.disabled}
            />
          </div>
          <hr />
          <div className="tabs_spinner">
            <Button
              type="button"
              color="success"
              className="icon btn btn-prev btn-success btn-sm pull-left"
              onClick={props.previousTab}
              disabled={props.model.disabled}
            >
              <p>
                <ChevronLeftIcon /> {t("previous")}
              </p>
            </Button>
            <Button
              type="button"
              color="success"
              className="icon icon--right btn btn-next btn-success btn-sm pull-right"
              onClick={props.nextTab}
              disabled={props.model.disabled}
            >
              <p>
                {t("next")} <ChevronRightIcon />
              </p>
            </Button>
          </div>
        </Col>
      </Row>
    </Container>
  );
};

// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => {
  return {
    locations: state.contacts.locations,
    allLocation: state.location.allLocation,
  };
};

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => {
  return {
    setAssociatedLocations: (data) =>
      dispatch(contactsActions.setAssociatedLocations(data)),
  };
};

//mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(LocationsTab);
