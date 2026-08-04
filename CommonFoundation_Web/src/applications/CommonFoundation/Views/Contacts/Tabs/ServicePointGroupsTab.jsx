import React from "react";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import LoadingIcon from "mdi-react/LoadingIcon";
import ChevronLeftIcon from "mdi-react/ChevronLeftIcon";
import { Container, Row, Col, Button } from "reactstrap";
import { contactsConstants } from "../../../Constants";
import { GENERIC_CRUD } from "../../../../../system";
import { allSharedComponents } from "../../../../../shared";
import { contactsActions } from "../../../Redux/Actions";

//You can extract any shared component needed from here.
const { MultiSelectTabComponent } = allSharedComponents;

const { COMPONENT_NAME } = contactsConstants;
const { CREATE, UPDATE } = GENERIC_CRUD;

const ServicePointGroupsTab = (props) => {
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
    filter: true,
    delete: false,
    actionColumn: false,
    checkboxColumn: true,
  };

  const tableHeaders = [
    {
      Header: "service_point_groups_name",
      accessor: "name",
    },
    {
      Header: "service_point_groups_code",
      accessor: "code",
    },
  ];

  const elementPrivilegesKeys = {
    grid: "grid_serviceGroup",
    btnAdd: "btn_addServiceGroup",
    btnDelete: "btn_deleteServiceGroup",
  };

  return (
    <Container>
      <Row>
        <Col>
          <div className="tab__height tabs__table">
            <MultiSelectTabComponent
              headerTitle="service_groups"
              toastMessage="please_select_service_group"
              tableHeaders={[...tableHeaders]}
              gridConfiguration={gridConfiguration}
              multiSelectGridConfiguration={multiSelectGridConfiguration}
              elementPrivilegesKeys={elementPrivilegesKeys}
              gridData={props.servicePointGroups}
              gridAllData={props.allServiceGroups}
              setGridData={props.setAssociatedServicePointGroups}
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
const mapStateToProps = (state) => {
  return {
    spinnerActions: state.system.spinnerActions,
    servicePointGroups: state.contacts.servicePointGroups,
    allServiceGroups: state.serviceGroups.allServiceGroups,
  };
};

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => {
  return {
    setAssociatedServicePointGroups: (data) =>
      dispatch(contactsActions.setAssociatedServicePointGroups(data)),
  };
};

//mapping actions via props
export default connect(
  mapStateToProps,
  mapDispatchToProps
)(ServicePointGroupsTab);
