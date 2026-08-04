import React from "react";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import ChevronLeftIcon from "mdi-react/ChevronLeftIcon";
import ChevronRightIcon from "mdi-react/ChevronRightIcon";
import { Container, Row, Col, Button } from "reactstrap";
import { filterTypesConstant } from "../../../Constants";
import { servicePointsActions } from "../../../Redux/Actions";
import { allSharedComponents } from "../../../../../shared";

//You can extract any shared component needed from here.
const { MultiSelectTabComponent } = allSharedComponents;

const ServiceGroupsTab = (props) => {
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
      Header: "service_point_groups_name",
      accessor: "name",
      type: filterTypesConstant.TEXT,
      relational: filterTypesConstant.NONRELATIONAL,
    },
    {
      Header: "service_point_groups_code",
      accessor: "code",
      type: filterTypesConstant.TEXT,
      relational: filterTypesConstant.NONRELATIONAL,
    },
  ];

  const elementPrivilegesKeys = {
    btnAdd: "btn_addServiceGroup",
    btnDelete: "btn_deleteServiceGroup",
    grid: "grid_serviceGroup",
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
              headerTitle="service_groups"
              elementPrivilegesKeys={elementPrivilegesKeys}
              toastMessage="please_select_service_group"
              gridData={props.serviceGroups}
              gridAllData={props.allServiceGroups}
              setGridData={props.setServiceGroups}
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
    serviceGroups: state.servicePoints.serviceGroups,
    allServiceGroups: state.serviceGroups.allServiceGroups,
  };
};

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => {
  return {
    setServiceGroups: (data) =>
      dispatch(servicePointsActions.setServiceGroups(data)),
  };
};

//mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(ServiceGroupsTab);
