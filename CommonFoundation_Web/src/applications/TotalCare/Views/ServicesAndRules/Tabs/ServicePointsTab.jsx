import React from "react";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import ChevronLeftIcon from "mdi-react/ChevronLeftIcon";
import ChevronRightIcon from "mdi-react/ChevronRightIcon";
import { Button, Col, Container, Row } from "reactstrap";
import { allSharedComponents } from "../../../../../shared";
import { servicesAndRulesActions } from "../../../Redux/Actions";

//You can extract any shared component needed from here.
const { MultiSelectTabComponent } = allSharedComponents;

const ServicePointsTab = (props) => {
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
      id: "name",
      Header: "service_points_name",
      accessor: "name",
    },
    {
      id: "code",
      Header: "service_points_code",
      accessor: "code",
    },
    {
      id: "ipAddress",
      Header: "service_points_ip_address",
      accessor: "ipAddress",
    },
    {
      id: "computerName",
      Header: "service_points_computer_name",
      accessor: "computerName",
    },
  ];

  const elementPrivilegesKeys = {
    btnAdd: "btn_add_service_points",
    btnDelete: "btn_delete_service_points",
    grid: "grid_service_points",
  };

  const servicePointsHandler = (data) => {
    let object = props.formState;
    object.servicePoints = [...data];
    props.setFormState({ ...object });
  };

  return (
    <Container>
      <Row>
        <Col>
          <div className="tab__height tabs__table">
            <MultiSelectTabComponent
              tableHeaders={[...tableHeaders]}
              gridConfiguration={gridConfiguration}
              multiSelectGridConfiguration={multiSelectGridConfiguration}
              headerTitle="service_points"
              elementPrivilegesKeys={elementPrivilegesKeys}
              toastMessage="please_select_service_point"
              gridData={
                props.formState.servicePoints
                  ? props.formState.servicePoints
                  : []
              }
              gridAllData={props.allServicePoints}
              setGridData={servicePointsHandler}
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
const mapStateToProps = (state) => ({
  allServicePoints: state.totalCareServicePoints.allServicePoints,
  formState: state.servicesAndRules.formState,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  setFormState: (data) => dispatch(servicesAndRulesActions.setFormState(data)),
});

// mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(ServicePointsTab);
