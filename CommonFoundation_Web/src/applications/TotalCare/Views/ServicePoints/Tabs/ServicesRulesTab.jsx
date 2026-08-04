import React from "react";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import LoadingIcon from "mdi-react/LoadingIcon";
import ChevronLeftIcon from "mdi-react/ChevronLeftIcon";
import { Button, Container, Row, Col } from "reactstrap";
import { servicePointsConstants } from "../../../Constants";
import { GENERIC_CRUD } from "../../../../../system";
import { allSharedComponents } from "../../../../../shared";
import { servicePointsActions } from "../../../Redux/Actions";

const { COMPONENT_NAME } = servicePointsConstants;
const { CREATE, UPDATE } = GENERIC_CRUD;

//You can extract any shared component needed from here.
const { MultiSelectTabComponent } = allSharedComponents;

const ServicesRulesTab = (props) => {
  const { t } = useTranslation("common");

  const spinner = React.useCallback(
    (type) =>
      props.spinnerActions.findIndex((f) => f === COMPONENT_NAME + type),
    [props.spinnerActions]
  );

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
    delete: false,
    filter: true,
    actionColumn: false,
    checkboxColumn: true,
  };

  const tableHeaders = [
    {
      Header: "service_short_description",
      accessor: "serviceName",
    },
    {
      Header: "critical",
      accessor: "isCritical",
      Cell: (props) => {
        return props.cell.value ? "Yes" : "No";
      },
    },
  ];

  const elementPrivilegesKeys = {
    btnAdd: "btn_add_services_rules",
    btnDelete: "btn_delete_services_rules",
    grid: "grid_services_rules",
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
              headerTitle="services_rules"
              elementPrivilegesKeys={elementPrivilegesKeys}
              toastMessage="please_select_services_rules"
              gridData={props.servicesRules}
              gridAllData={props.allServicesRules}
              setGridData={props.setAssociatedServicesRules}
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
            {spinner(CREATE + UPDATE) > -1 ? (
              <div className="text-center mr-3">
                <div className="spinner">
                  <LoadingIcon />
                </div>
              </div>
            ) : (
              <Button
                type="button"
                color="success"
                className="btn btn-submit btn-success btn-sm pull-right"
                disabled={props.model.disabled}
                onClick={() => props.onSubmit()}
              >
                {props.model.id ? t("update") : t("submit")}
              </Button>
            )}
          </div>
        </Col>
      </Row>
    </Container>
  );
};
// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => ({
  spinnerActions: state.system.spinnerActions,
  servicesRules: state.totalCareServicePoints.servicesRules,
  allServicesRules: state.servicesAndRules.allServicesRules,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  setAssociatedServicesRules: (data) =>
    dispatch(servicePointsActions.setAssociatedServicesRules(data)),
});

// mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(ServicesRulesTab);
