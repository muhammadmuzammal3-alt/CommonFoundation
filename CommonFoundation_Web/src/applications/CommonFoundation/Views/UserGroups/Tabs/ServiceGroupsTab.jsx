import React, { useState, useEffect } from "react";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import { Container, Row, Col, Button, ButtonGroup } from "reactstrap";
import { filterTypesConstant } from "../../../Constants";
import { userGroupActions } from "../../../Redux/Actions";
import {
  GLOBAL_TABLE_ACTIONS,
  SCREEN_ELEMENT_TYPES,
} from "../../../../../system";
import { toast } from "react-toastify";
import { allSharedComponents, customToast } from "../../../../../shared";

//You can extract any shared component needed from here.
const { Protect, DragableModal, ReactTableWithoutPagination } =
  allSharedComponents;

let selectedServiceGroupRows = [];

const ServiceGroupTab = (props) => {
  const { t } = useTranslation("common");

  const [modal, setModal] = useState(false);
  const [, setselectedRow] = useState({ id: 0, value: false });

  const [serviceGroups, setServiceGroups] = useState([]);
  const [uniqueServiceGroups, setUniqueServiceGroups] = useState([]);

  const TableConfiguration = {
    actionColumn: true,
    edit: false,
    delete: true,
    view: false,
    checkboxColumn: false,
  };

  const newTableConfiguration = {
    actionColumn: false,
    edit: false,
    delete: false,
    view: false,
    checkboxColumn: true,
    filter: true,
  };

  const serviceGroupsHeaders = [
    {
      id: "name",
      Header: "service_point_groups_name", 
      accessor: "name",
      type: filterTypesConstant.TEXT,
    },
    {
      id: "code",
      Header: "service_point_groups_code",
      accessor: "code",
      type: filterTypesConstant.TEXT,
    },
  ];

  const toggle = () => {
    setModal(!modal);
  };

  const setSelectedServiceGroupRows = (data) => {
    selectedServiceGroupRows = data;
  };

  const resetModalData = () => {
    selectedServiceGroupRows = [];
    setselectedRow({ id: 0, value: false });
  };

  const getColumnData = (data, action) => {
    if (action === GLOBAL_TABLE_ACTIONS.DELETE) {
      const remainingData = serviceGroups.filter((x) => x.id !== data.id);
      props.setAssociatedServiceGroups(remainingData);

      const uniqueServiceGroups = props.allServiceGroups.filter((f) =>
        remainingData.every((u) => u.id !== f.id)
      );
      setUniqueServiceGroups(uniqueServiceGroups);
    }
  };

  const handleSubmit = () => {
    if (selectedServiceGroupRows.length < 1) {
      customToast(t("please_select_service_group"), toast.TYPE.ERROR);
      return;
    }

    let updatedServiceGroups = [];
    props.allServiceGroups.forEach((serviceGroup) => {
      if (selectedServiceGroupRows.includes(serviceGroup.id)) {
        updatedServiceGroups.push(serviceGroup);
      }
    });

    updatedServiceGroups = [...updatedServiceGroups, ...props.serviceGroups];

    const uniqueServiceGroups = props.allServiceGroups.filter((f) =>
      updatedServiceGroups.every((u) => u.id !== f.id)
    );

    setUniqueServiceGroups(uniqueServiceGroups);
    props.setAssociatedServiceGroups(updatedServiceGroups);

    toggle(false);
    resetModalData();
  };

  useEffect(() => {
    setServiceGroups([...props.serviceGroups]);
  }, [props.serviceGroups]);

  useEffect(() => {
    let uniqueServiceGroups = [];
    if (props.serviceGroups.length > 0) {
      uniqueServiceGroups = props.allServiceGroups.filter((f) =>
        [...props.serviceGroups].every((u) => u.id !== f.id)
      );
      setUniqueServiceGroups(uniqueServiceGroups);
    } else {
      setUniqueServiceGroups(props.allServiceGroups);
    }
    //eslint-disable-next-line
  }, [props.serviceGroups, props.allServiceGroups]);

  return (
    <>
      <div className="role-card p-2">
        <div className="row m-0">
          <div className="col">
            <ButtonGroup className="pull-right">
              <Protect
                itemType={SCREEN_ELEMENT_TYPES.FIELD}
                itemName="btn_addServiceGroup"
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
          itemName="serviceGroupTab_grid"
        >
          <ReactTableWithoutPagination
            disabled={props.model.disabled}
            getData={getColumnData}
            columns={[...serviceGroupsHeaders]}
            data={[...serviceGroups]}
            tableConfiguration={TableConfiguration}
            itemName="btn_deleteServiceGroup"
          />
        </Protect>
      </div>
      <DragableModal
        classHandle="second-handle"
        size="lg"
        toggle={toggle}
        modal={modal}
        headerTitle={t("service_groups")}
      >
        <Container>
          <Row>
            <Col>
              <div className="form-height-without-tabs scrollable">
                <ReactTableWithoutPagination
                  nestedModal
                  getData={getColumnData}
                  columns={[...serviceGroupsHeaders]}
                  data={[...uniqueServiceGroups]}
                  tableConfiguration={newTableConfiguration}
                  setSelectedMachineRows={setSelectedServiceGroupRows}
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
const mapStateToProps = (state) => ({
  allServiceGroups: state.serviceGroups.allServiceGroups,
  serviceGroups: state.userGroup.serviceGroups,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  setAssociatedServiceGroups: (data) =>
    dispatch(userGroupActions.setAssociatedServiceGroups(data)),
});

// mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(ServiceGroupTab);
