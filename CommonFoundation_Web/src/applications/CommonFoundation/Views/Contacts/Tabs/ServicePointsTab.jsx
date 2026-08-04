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

const ServicePointsTab = (props) => {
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
      Header: "service_points_name",
      accessor: "name",
    },
    {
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
    grid: "grid_service_points",
    btnAdd: "btn_add_service_points",
    btnDelete: "btn_delete_service_points",
  };

  return (
    <Container>
      <Row>
        <Col>
          <div className="tab__height tabs__table">
            <MultiSelectTabComponent
              headerTitle="service_points"
              toastMessage="please_select_service_point"
              tableHeaders={[...tableHeaders]}
              gridConfiguration={gridConfiguration}
              multiSelectGridConfiguration={multiSelectGridConfiguration}
              elementPrivilegesKeys={elementPrivilegesKeys}
              gridData={props.servicePoints}
              gridAllData={props.allServicePoints}
              setGridData={props.setAssociatedServicePoints}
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
    servicePoints: state.contacts.servicePoints,
    allServicePoints: state.servicePoints.allServicePoints,
  };
};

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => {
  return {
    setAssociatedServicePoints: (data) =>
      dispatch(contactsActions.setAssociatedServicePoints(data)),
  };
};

//mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(ServicePointsTab);
