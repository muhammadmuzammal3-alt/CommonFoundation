import React from "react";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import LoadingIcon from "mdi-react/LoadingIcon";
import ChevronLeftIcon from "mdi-react/ChevronLeftIcon";
import { Button, Container, Row, Col } from "reactstrap";
import { allSharedComponents } from "../../../../../shared";
import { servicesAndRulesActions } from "../../../Redux/Actions";
import { servicesAndRulesConstants } from "../../../Constants";
import { GENERIC_CRUD } from "../../../../../system";

//You can extract any shared component needed from here.
const { MultiSelectTabComponent } = allSharedComponents;

const { COMPONENT_NAME } = servicesAndRulesConstants;
const { CREATE, UPDATE } = GENERIC_CRUD;

const ServicePointsGroupsTab = (props) => {
  const { t } = useTranslation("common");

  const spinner = React.useCallback(
    (type) =>
      props.spinnerActions.findIndex((f) => f === COMPONENT_NAME + type),
    [props.spinnerActions]
  );

  const gridConfiguration = {
    edit: false,
    delete: true,
    view: false,
    actionColumn: true,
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
      Header: "service_point_groups_name",
      accessor: "name",
    },
    {
      id: "code",
      Header: "service_point_groups_code",
      accessor: "code",
    },
  ];

  const elementPrivilegesKeys = {
    btnAdd: "btn_add_service_groups",
    btnDelete: "btn_delete_service_groups",
    grid: "grid_service_groups",
  };

  const servicePointsGroupsHandler = (data) => {
    let object = props.formState;
    object.servicePointsGroups = [...data];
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
              headerTitle="service_groups"
              elementPrivilegesKeys={elementPrivilegesKeys}
              toastMessage="please_select_service_group"
              gridData={
                props.formState.servicePointsGroups
                  ? props.formState.servicePointsGroups
                  : []
              }
              gridAllData={props.allServicePointsGroups}
              setGridData={servicePointsGroupsHandler}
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
  allServicePointsGroups: state.servicesAndRules.allServicePointsGroups,
  formState: state.servicesAndRules.formState,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  setFormState: (data) => dispatch(servicesAndRulesActions.setFormState(data)),
});

// mapping actions via props
export default connect(
  mapStateToProps,
  mapDispatchToProps
)(ServicePointsGroupsTab);
