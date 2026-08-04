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

let selectedUserGroupRows = [];

const UserGroupTab = (props) => {
  const { t } = useTranslation("common");

  const [modal, setModal] = useState(false);
  const [, setselectedRow] = useState({ id: 0, value: false });

  const [userGroups, setUserGroups] = useState([]);
  const [uniqueUserGroups, setUniqueUserGroups] = useState([]);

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

  const userGroupsHeaders = [
    {
      Header: "user_groups_name",
      accessor: "name",
      type: filterTypesConstant.TEXT,
      relational: filterTypesConstant.NONRELATIONAL,
    },
    {
      Header: "user_groups_description",
      accessor: "description",
      type: filterTypesConstant.TEXT,
      relational: filterTypesConstant.NONRELATIONAL,
    },
  ];

  const toggle = () => {
    setModal(!modal);
  };

  const setSelectedUserGroupRows = (data) => {
    selectedUserGroupRows = data;
  };

  const resetModalData = () => {
    selectedUserGroupRows = [];
    setselectedRow({ id: 0, value: false });
  };

  const getColumnData = (data, action) => {
    if (action === GLOBAL_TABLE_ACTIONS.DELETE) {
      const remainingData = userGroups.filter((x) => x.id !== data.id);
      props.setAssociatedUserGroups(remainingData);

      const uniqueUserGroups = props.allUserGroups.filter((f) =>
        remainingData.every((u) => u.id !== f.id)
      );
      setUniqueUserGroups(uniqueUserGroups);
    }
  };

  const handleSubmit = () => {
    if (selectedUserGroupRows.length < 1) {
      customToast(t("please_select_user_group"), toast.TYPE.ERROR);
      return;
    }

    let updatedUserGroups = [];
    props.allUserGroups.forEach((userGroup) => {
      if (selectedUserGroupRows.includes(userGroup.id)) {
        updatedUserGroups.push(userGroup);
      }
    });

    updatedUserGroups = [...updatedUserGroups, ...props.userGroups];

    const uniqueUserGroups = props.allUserGroups.filter((f) =>
      updatedUserGroups.every((u) => u.id !== f.id)
    );

    setUniqueUserGroups(uniqueUserGroups);
    props.setAssociatedUserGroups(updatedUserGroups);

    toggle(false);
    resetModalData();
  };

  useEffect(() => {
    setUserGroups([...props.userGroups]);
  }, [props.userGroups]);

  useEffect(() => {
    let uniqueUserGroups = [];
    if (props.userGroups.length > 0) {
      uniqueUserGroups = props.allUserGroups.filter((f) =>
        [...props.userGroups].every((u) => u.id !== f.id)
      );
      setUniqueUserGroups(uniqueUserGroups);
    } else {
      setUniqueUserGroups(props.allUserGroups);
    }
    //eslint-disable-next-line
  }, [props.userGroups, props.allUserGroups]);

  return (
    <>
      <div className="role-card p-2">
        <div className="row m-0">
          <div className="col">
            <ButtonGroup className="pull-right">
              <Protect
                itemType={SCREEN_ELEMENT_TYPES.FIELD}
                itemName="btn_addUserGroups"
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
          itemName="grid_userGroup"
        >
          <ReactTableWithoutPagination
            disabled={props.model.disabled}
            getData={getColumnData}
            columns={[...userGroupsHeaders]}
            data={[...userGroups]}
            tableConfiguration={TableConfiguration}
            itemName="btn_deleteUserGroups"
          />
        </Protect>
      </div>
      <DragableModal
        classHandle="second-handle"
        size="lg"
        toggle={toggle}
        modal={modal}
        headerTitle={t("user_groups")}
      >
        <Container>
          <Row>
            <Col>
              <div className="form-height-without-tabs scrollable">
                <ReactTableWithoutPagination
                  nestedModal
                  getData={getColumnData}
                  columns={[...userGroupsHeaders]}
                  data={[...uniqueUserGroups]}
                  tableConfiguration={newTableConfiguration}
                  setSelectedMachineRows={setSelectedUserGroupRows}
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
  allUserGroups: state.userGroup.allUserGroups,
  userGroups: state.tcServiceGroups.userGroups,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  setAssociatedUserGroups: (data) =>
    dispatch(tcServiceGroupsActions.setAssociatedUserGroups(data)),
});

// mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(UserGroupTab);
