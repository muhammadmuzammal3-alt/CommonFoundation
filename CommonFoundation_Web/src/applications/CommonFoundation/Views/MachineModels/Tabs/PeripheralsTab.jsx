import React from "react";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import LoadingIcon from "mdi-react/LoadingIcon";
import ChevronLeftIcon from "mdi-react/ChevronLeftIcon";
import { Container, Row, Col, Button } from "reactstrap";
import {
  filterTypesConstant,
  machineModelsConstants,
} from "../../../Constants";
import { GENERIC_CRUD } from "../../../../../system";
import { allSharedComponents } from "../../../../../shared";
import { machineModelsActions } from "../../../Redux/Actions";

//You can extract any shared component needed from here.
const { MultiSelectTabComponent } = allSharedComponents;

const { COMPONENT_NAME } = machineModelsConstants;
const { CREATE, UPDATE } = GENERIC_CRUD;

const PeripheralsTab = (props) => {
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
      Header: t("peripherals_name"),
      accessor: "name",
      type: filterTypesConstant.TEXT,
      relational: filterTypesConstant.NONRELATIONAL,
    },
    {
      Header: t("peripherals_code"),
      accessor: "code",
      type: filterTypesConstant.TEXT,
      relational: filterTypesConstant.NONRELATIONAL,
    },
    {
      Header: "peripherals_types",
      accessor: "peripheralType.name",
      type: filterTypesConstant.TEXT,
      relational: filterTypesConstant.RELATIONAL,
      filter: "configurationalData",
      Cell: ({ value }) => (value ? t(value) : ""),
    },
  ];

  const elementPrivilegesKeys = {
    grid: "grid_machineModelPeripheral",
    btnAdd: "btn_addPeripheral",
    btnDelete: "btn_deletePeripheral",
  };

  return (
    <Container>
      <Row>
        <Col>
          <div className="tab__height tabs__table">
            <MultiSelectTabComponent
              headerTitle="peripherals"
              toastMessage="please_select_peripheral"
              tableHeaders={[...tableHeaders]}
              gridConfiguration={gridConfiguration}
              multiSelectGridConfiguration={multiSelectGridConfiguration}
              elementPrivilegesKeys={elementPrivilegesKeys}
              gridData={props.machineModelPeripherals}
              gridAllData={props.allPeripherals}
              setGridData={props.setMachineModelPeripherals}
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
    allPeripherals: state.peripherals.allPeripherals,
    machineModelPeripherals: state.machineModels.machineModelPeripherals,
  };
};

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => {
  return {
    setMachineModelPeripherals: (data) =>
      dispatch(machineModelsActions.setMachineModelPeripherals(data)),
  };
};

//mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(PeripheralsTab);
