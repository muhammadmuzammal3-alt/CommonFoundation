import React, { useState, useEffect } from "react";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import { Container, Row, Col, Button, ButtonGroup } from "reactstrap";
import { filterTypesConstant } from "../../../Constants";
import { machineConfigurationActions } from "../../../Redux/Actions";
import {
  SCREEN_ELEMENT_TYPES,
  GLOBAL_TABLE_ACTIONS,
} from "../../../../../system";
import { toast } from "react-toastify";
import { allSharedComponents, customToast } from "../../../../../shared";

//You can extract any shared component needed from here.
const { Protect, DragableModal, ReactTableWithoutPagination } =
  allSharedComponents;

let selectedMachineConfigurationRows = [];

const PeripheralsTab = (props) => {
  const { t } = useTranslation("common");

  const [modal, setModal] = useState(false);
  const [, setselectedRow] = useState({ id: 0, value: false });

  const [machineConfigurationPeripherals, setMachineConfigurationPeripherals] =
    useState([]);
  const [
    uniqueMachineConfigurationPeripherals,
    setUniqueMachineConfigurationPeripherals,
  ] = useState([]);

  const TableConfiguration = {
    actionColumn: true,
    edit: false,
    delete: true,
    view: false,
    checkboxColumn: false,
  };

  const newPeripheralsTableConfiguration = {
    actionColumn: false,
    edit: false,
    delete: false,
    view: false,
    checkboxColumn: true,
    filter: true,
  };

  const newPeripheralsheaders = [
    {
      Header: "peripherals_name",
      accessor: "name",
      type: filterTypesConstant.TEXT,
      relational: filterTypesConstant.NONRELATIONAL,
    },
    {
      Header: "peripherals_code",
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

  const Peripheralsheaders = [
    {
      Header: "peripherals_name",
      accessor: "name",
      type: filterTypesConstant.TEXT,
      relational: filterTypesConstant.NONRELATIONAL,
    },
    {
      Header: "peripherals_code",
      accessor: "code",
      type: filterTypesConstant.TEXT,
      relational: filterTypesConstant.NONRELATIONAL,
    },
    {
      Header: "peripherals_types",
      accessor: "peripheralType.name",
      type: filterTypesConstant.TEXT,
      relational: filterTypesConstant.RELATIONAL,
      Cell: ({ value }) => (value ? t(value) : ""),
    },
  ];

  const toggle = () => {
    setModal(!modal);
  };

  const setSelectedMachineConfigurationRows = (data) => {
    selectedMachineConfigurationRows = data;
  };

  const resetModalData = () => {
    selectedMachineConfigurationRows = [];
    setselectedRow({ id: 0, value: false });
  };

  const getColumnData = (data, action) => {
    if (action === GLOBAL_TABLE_ACTIONS.DELETE) {
      const remainingData = machineConfigurationPeripherals.filter(
        (x) => x.id !== data.id
      );
      props.setMachineConfigurationPeripherals(remainingData);

      const uniqueMachineConfigurationPeripherals = props.allPeripherals.filter(
        (f) => remainingData.every((u) => u.id !== f.id)
      );
      setUniqueMachineConfigurationPeripherals(
        uniqueMachineConfigurationPeripherals
      );
    }
  };

  const handleSubmit = () => {
    if (selectedMachineConfigurationRows.length < 1) {
      customToast(t("please_select_peripheral"), toast.TYPE.ERROR);
      return;
    }

    let updatedMachineConfigurationPeripherals = [];
    props.allPeripherals.forEach((peripheral) => {
      if (selectedMachineConfigurationRows.includes(peripheral.id)) {
        updatedMachineConfigurationPeripherals.push(peripheral);
      }
    });

    updatedMachineConfigurationPeripherals = [
      ...updatedMachineConfigurationPeripherals,
      ...props.machineConfigurationPeripherals,
    ];

    const uniqueMachineConfigurationPeripherals = props.allPeripherals.filter(
      (f) => updatedMachineConfigurationPeripherals.every((u) => u.id !== f.id)
    );

    setUniqueMachineConfigurationPeripherals(
      uniqueMachineConfigurationPeripherals
    );
    props.setMachineConfigurationPeripherals(
      updatedMachineConfigurationPeripherals
    );

    toggle(false);
    resetModalData();
  };

  useEffect(() => {
    setMachineConfigurationPeripherals([
      ...props.machineConfigurationPeripherals,
    ]);
  }, [props.machineConfigurationPeripherals]);

  useEffect(() => {
    let uniqueMachineConfigurationPeripherals = [];
    if (props.machineConfigurationPeripherals.length > 0) {
      uniqueMachineConfigurationPeripherals = props.allPeripherals.filter((f) =>
        [...props.machineConfigurationPeripherals].every((u) => u.id !== f.id)
      );
      setUniqueMachineConfigurationPeripherals(
        uniqueMachineConfigurationPeripherals
      );
    } else {
      setUniqueMachineConfigurationPeripherals(props.allPeripherals);
    }
    //eslint-disable-next-line
  }, [props.machineConfigurationPeripherals, props.allPeripherals]);

  return (
    <>
      <div className="role-card p-2">
        <div className="row m-0">
          <div className="col">
            <ButtonGroup className="pull-right">
              <Protect
                itemType={SCREEN_ELEMENT_TYPES.FIELD}
                itemName="machineConfigurationPeripherals_add"
              >
                <Button
                  disabled={props.model.disabled}
                  color="success"
                  onClick={() => {
                    toggle(true);
                  }}
                >
                  <i className="fa  fa-plus" />
                </Button>
              </Protect>
            </ButtonGroup>
          </div>
        </div>
        <Protect
          itemType={SCREEN_ELEMENT_TYPES.TABLE}
          itemName="grid_machineConfigurationPeripherals"
        >
          <ReactTableWithoutPagination
            disabled={props.model.disabled}
            getData={getColumnData}
            columns={Peripheralsheaders}
            data={[...machineConfigurationPeripherals]}
            tableConfiguration={TableConfiguration}
            itemName="machineConfigurationPeripherals_delete"
          />
        </Protect>
      </div>
      <DragableModal
        classHandle="second-handle"
        size="lg"
        toggle={toggle}
        modal={modal}
        headerTitle={t("peripherals")}
      >
        <Container>
          <Row>
            <Col>
              <div className="form-height-without-tabs scrollable">
                <ReactTableWithoutPagination
                  nestedModal
                  getData={getColumnData}
                  columns={newPeripheralsheaders}
                  data={[...uniqueMachineConfigurationPeripherals]}
                  tableConfiguration={newPeripheralsTableConfiguration}
                  setSelectedMachineRows={setSelectedMachineConfigurationRows}
                />
              </div>
              <hr />
              <Button
                type="submit"
                className="submit-button"
                color="success"
                onClick={() => {
                  handleSubmit();
                }}
                disabled={props.model.disabled}
              >
                {t("submit")}
              </Button>
            </Col>
          </Row>
        </Container>
      </DragableModal>
    </>
  );
};

// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => ({
  allPeripherals: state.machineModels.machineModelPeripherals,
  machineConfigurationPeripherals:
    state.machineConfiguration.machineConfigurationPeripherals,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  setMachineConfigurationPeripherals: (data) =>
    dispatch(
      machineConfigurationActions.setMachineConfigurationPeripherals(data)
    ),
});

// mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(PeripheralsTab);
