import React, { useState, useEffect } from "react";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import { Container, Row, Col, Button, ButtonGroup } from "reactstrap";
import { filterTypesConstant } from "../../../Constants";
import { tcServiceGroupsActions } from "../../../Redux/Actions";
import {
  SCREEN_ELEMENT_TYPES,
  GLOBAL_TABLE_ACTIONS,
} from "../../../../../system";
import { toast } from "react-toastify";
import { allSharedComponents, customToast } from "../../../../../shared";

//You can extract any shared component needed from here.
const { Protect, DragableModal, ReactTableWithoutPagination } =
  allSharedComponents;

let selectedServicePointRows = [];

const ServicePointsTab = (props) => {
  const { t } = useTranslation("common");

  const [modal, setModal] = useState(false);

  const [servicePoints, setServicePoints] = useState([]);
  const [uniqueServicePoints, setUniqueServicePoints] = useState([]);

  const TableConfiguration = {
    actionColumn: true,
    edit: false,
    delete: true,
    view: false,
    checkboxColumn: false,
  };

  const newServicePointsTableConfiguration = {
    actionColumn: false,
    edit: false,
    delete: false,
    view: false,
    checkboxColumn: true,
    filter: true,
  };

  const ServicePointsHeaders = [
    {
      Header: t("service_points_name"),
      accessor: "name",
      type: filterTypesConstant.TEXT,
      relational: filterTypesConstant.NONRELATIONAL,
    },
    {
      Header: t("service_points_code"),
      accessor: "code",
      type: filterTypesConstant.TEXT,
      relational: filterTypesConstant.NONRELATIONAL,
    },
    {
      id: "ipAddress",
      Header: "service_points_ip_address", 
      accessor: "ipAddress",
      type: filterTypesConstant.TEXT,
      relational: filterTypesConstant.NONRELATIONAL,
    },
    {
      id: "computerName",
      Header: "service_points_computer_name",
      accessor: "computerName",
      type: filterTypesConstant.TEXT,
      relational: filterTypesConstant.NONRELATIONAL,
    },
  ];

  const toggle = (flag) => {
    setModal(!modal);
  };

  const setSelectedServicePointRows = (data) => {
    selectedServicePointRows = data;
  };
  //getting row values from child data table for delete

  const getColumnData = (data, action) => {
    if (action === GLOBAL_TABLE_ACTIONS.DELETE) {
      let remainingData = servicePoints.filter((x) => x.id !== data.id);
      props.setServicePoints(remainingData);

      let uniqueServicePoints = props.allServicePoints.filter((f) =>
        remainingData.every((u) => u.id !== f.id)
      );
      setUniqueServicePoints(uniqueServicePoints);
    }
  };

  const handleSubmit = () => {
    if (selectedServicePointRows.length < 1) {
      customToast(t("please_select_service_point"), toast.TYPE.ERROR);
      return;
    }

    let updatedServicePoints = [];
    // eslint-disable-next-line
    props.allServicePoints.map((peripheral) => {
      if (selectedServicePointRows.includes(peripheral.id)) {
        updatedServicePoints.push(peripheral);
      }
    });

    updatedServicePoints = [...updatedServicePoints, ...props.servicePoints];

    let uniqueServicePoints = props.allServicePoints.filter((f) =>
      updatedServicePoints.every((u) => u.id !== f.id)
    );

    setUniqueServicePoints(uniqueServicePoints);
    props.setServicePoints(updatedServicePoints);

    toggle(false);
    resetModalData();
  };

  useEffect(() => {
    setServicePoints(props.servicePoints);
    let uniqueServicePoints = [];
    if (props.servicePoints.length > 0) {
      uniqueServicePoints = props.allServicePoints.filter((f) =>
        props.servicePoints.every((u) => u.id !== f.id)
      );
      setUniqueServicePoints(uniqueServicePoints);
    } else {
      setUniqueServicePoints(props.allServicePoints);
    }
    //eslint-disable-next-line
  }, [props.servicePoints]);

  const resetModalData = () => {
    selectedServicePointRows = [];
  };

  return (
    <>
      <div className="role-card p-2">
        <div className="row m-0">
          <div className="col">
            <ButtonGroup className="pull-right">
              <Protect
                itemType={SCREEN_ELEMENT_TYPES.BUTTON}
                itemName="btn_addServicePoints"
              >
                <Button
                  color="success"
                  disabled={props.model.disabled}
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
          itemName="grid_servicePoints"
        >
          <ReactTableWithoutPagination
            disabled={props.model.disabled}
            getData={getColumnData}
            columns={[...ServicePointsHeaders]}
            data={servicePoints}
            tableConfiguration={TableConfiguration}
            itemName="btn_deleteServicePoints"
          />
        </Protect>
      </div>
      <DragableModal
        classHandle="second-handle"
        size="lg"
        toggle={toggle}
        modal={modal}
        headerTitle={t("service_points")}
      >
        <Container>
          <Row>
            <Col>
              <div className="form-height-without-tabs scrollable">
                <ReactTableWithoutPagination
                  nestedModal
                  getData={getColumnData}
                  columns={[...ServicePointsHeaders]}
                  data={uniqueServicePoints}
                  tableConfiguration={newServicePointsTableConfiguration}
                  setSelectedMachineRows={setSelectedServicePointRows}
                />
              </div>
              <hr />
              <Protect
                itemType={SCREEN_ELEMENT_TYPES.BUTTON}
                itemName="btn_submit"
              >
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
              </Protect>
            </Col>
          </Row>
        </Container>
      </DragableModal>
    </>
  );
};

// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => {
  return {
    servicePoints: state.tcServiceGroups.servicePoints,
    allServicePoints: state.servicePoints.allServicePoints,
  };
};

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => {
  return {
    setServicePoints: (data) =>
      dispatch(tcServiceGroupsActions.setServicePoints(data)),
  };
};

//mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(ServicePointsTab);
